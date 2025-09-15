using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using Pharm.Models.ViewModels.DetailsViewModel;
using Pharm.Models.ViewModels.ShoppingCartVM;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ThermometersController : Controller
    {
        private readonly IThermometerServices _thermometerServices;
        private readonly IShoppingCartThermometerServices _shoppingCartThermometer;

        public ThermometersController(IThermometerServices thermometerServices, IShoppingCartThermometerServices shoppingCartThermometer)
        {
            _thermometerServices = thermometerServices;
            _shoppingCartThermometer = shoppingCartThermometer;
        }
        public IActionResult Index(int? page)
        {
            var thermometers = _thermometerServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(thermometers);
        }

        [HttpGet]
        public IActionResult ThermometerDetails(int thermometerId)
        {
            ShoppingCartThermometer shoppingCartThermometer = new ShoppingCartThermometer
            {
                Thermometer = _thermometerServices.GetFirstOrDefault(x => x.Id == thermometerId),
                ThermometerId = thermometerId,
                Count = 1
            };
            return View(shoppingCartThermometer);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult ThermometerDetails(ShoppingCartThermometer shoppingCartThermometer)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartThermometer.ApplicationUserId = claim.Value;

            ShoppingCartThermometer cartFromDb = _shoppingCartThermometer.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.ThermometerId == shoppingCartThermometer.ThermometerId);

            if(cartFromDb == null)
            {
                _shoppingCartThermometer.Add(shoppingCartThermometer);

            }
            else
            {
                _shoppingCartThermometer.IncrementCount(cartFromDb, shoppingCartThermometer.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

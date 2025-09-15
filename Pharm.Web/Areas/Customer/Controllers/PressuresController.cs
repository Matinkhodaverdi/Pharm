using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using Pharm.Models.ViewModels.DetailsViewModel;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class PressuresController : Controller
    {
        private readonly IPressureServices _pressureServices;
        private readonly IShoppingCartPressureServices _shoppingCartPressure;

        public PressuresController(IPressureServices pressureServices, IShoppingCartPressureServices shoppingCartPressure)
        {
            _pressureServices = pressureServices;
            _shoppingCartPressure = shoppingCartPressure;
        }
        public IActionResult Index(int? page)
        {
            var Pressures = _pressureServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(Pressures);
        }

        [HttpGet]
        public IActionResult PressureDetails(int pressureId)
        {
            ShoppingCartPressure shoppingCartPressure = new ShoppingCartPressure
            {
                Pressure = _pressureServices.GetFirstOrDefault(x => x.Id == pressureId),
                PressureId = pressureId,
                Count = 1
            };
            return View(shoppingCartPressure);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult PressureDetails(ShoppingCartPressure shoppingCartPressure)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartPressure.ApplicationUserId = claim.Value;

            ShoppingCartPressure cartFromDb = _shoppingCartPressure.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.PressureId == shoppingCartPressure.PressureId);

            if(cartFromDb == null)
            {
                _shoppingCartPressure.Add(shoppingCartPressure);

            }
            else
            {
                _shoppingCartPressure.IncrementCount(cartFromDb, shoppingCartPressure.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class NasalTamponsController : Controller
    {
        private readonly INasalTamponServices _nasalTamponServices;
        private readonly IShoppingCartNasalTamponServices _shoppingCartNasalTamponServices;

        public NasalTamponsController(INasalTamponServices nasalTamponServices, IShoppingCartNasalTamponServices shoppingCartNasalTamponServices)
        {
            _nasalTamponServices = nasalTamponServices;
            _shoppingCartNasalTamponServices = shoppingCartNasalTamponServices;
        }
        public IActionResult Index(int? page)
        {
            var nasalTampons = _nasalTamponServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(nasalTampons);
        }

        [HttpGet]
        public IActionResult NasalTamponDetails(int nasalTamponId)
        {
            ShoppingCartNasalTampon shoppingCartNasalTampon = new ShoppingCartNasalTampon
            {
                NasalTampon = _nasalTamponServices.GetFirstOrDefault(x => x.Id == nasalTamponId),
                NasalTamponId = nasalTamponId,
                Count = 1
            };
            return View(shoppingCartNasalTampon);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult NasalTamponDetails(ShoppingCartNasalTampon shoppingCartNasalTampon)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartNasalTampon.ApplicationUserId = claim.Value;

            ShoppingCartNasalTampon cartFromDb = _shoppingCartNasalTamponServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.NasalTamponId == shoppingCartNasalTampon.NasalTamponId);

            if(cartFromDb == null)
            {
                _shoppingCartNasalTamponServices.Add(shoppingCartNasalTampon);

            }
            else
            {
                _shoppingCartNasalTamponServices.IncrementCount(cartFromDb, shoppingCartNasalTampon.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

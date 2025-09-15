using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class OptometriesController : Controller
    {
        private readonly IShoppingCartOptometryServices _shoppingCartOptometryServices;
        private readonly IOptometryServices _optometryServices;

        public OptometriesController(IShoppingCartOptometryServices shoppingCartOptometryServices,IOptometryServices optometryServices)
        {
            _shoppingCartOptometryServices = shoppingCartOptometryServices;
            _optometryServices = optometryServices;
        }
        public IActionResult Index(int? page)
        {
            var optometries = _optometryServices.GetAll().ToPagedList(page ?? 1,10);
            return View(optometries);
        }

        [HttpGet]
        public IActionResult OptometryDetails(int optometryId)
        {
            ShoppingCartOptometry shoppingCartOptometry = new ShoppingCartOptometry
            {
                Optometry = _optometryServices.GetFirstOrDefault(x => x.Id == optometryId),
                OptometryId = optometryId,
                Count = 1
            };
            return View(shoppingCartOptometry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult OptometryDetails(ShoppingCartOptometry shoppingCartOptometry)
        {
           var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartOptometry.ApplicationUserId = claim.Value;

            ShoppingCartOptometry cartFromDb = _shoppingCartOptometryServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.OptometryId == shoppingCartOptometry.OptometryId);
            if (cartFromDb == null)
            {
                _shoppingCartOptometryServices.Add(shoppingCartOptometry);
            }
        
            else
            {
                _shoppingCartOptometryServices.IncrementCount(cartFromDb, shoppingCartOptometry.Count);
            }
            return RedirectToAction("Index");
        }

    }
}

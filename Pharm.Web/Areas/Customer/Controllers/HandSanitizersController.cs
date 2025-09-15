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
    public class HandSanitizersController : Controller
    {
        private readonly IHandSanitizerServices _handSanitizerServices;
        private readonly IShoppingCartHandSanitizerServices _shoppingCartHandSanitizerServices;

        public HandSanitizersController(IHandSanitizerServices handSanitizerServices, IShoppingCartHandSanitizerServices shoppingCartHandSanitizerServices)
        {
            _handSanitizerServices = handSanitizerServices;
            _shoppingCartHandSanitizerServices = shoppingCartHandSanitizerServices;
        }
        public IActionResult Index(int? page)
        {
            var handSanitizers = _handSanitizerServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(handSanitizers);
        }

        [HttpGet]
        public IActionResult HandSanitizerDetails(int handSanitizerId)
        {
            ShoppingCartHandSanitizer shoppingCartHandSanitizer = new ShoppingCartHandSanitizer
            {
                HandSanitizer = _handSanitizerServices.GetFirstOrDefault(x => x.Id == handSanitizerId),
                HandSanitizerId = handSanitizerId,
                Count = 1
            };
            return View(shoppingCartHandSanitizer);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult HandSanitizerDetails(ShoppingCartHandSanitizer shoppingCartHandSanitizer)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartHandSanitizer.ApplicationUserId = claim.Value;

            ShoppingCartHandSanitizer cartFromDb = _shoppingCartHandSanitizerServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.HandSanitizerId == shoppingCartHandSanitizer.HandSanitizerId);

            if(cartFromDb == null)
            {
                _shoppingCartHandSanitizerServices.Add(shoppingCartHandSanitizer);

            }
            else
            {
                _shoppingCartHandSanitizerServices.IncrementCount(cartFromDb, shoppingCartHandSanitizer.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class UrostomBagsController : Controller
    {
        private readonly IUrostomBagServices _urostomBagServices;
        private readonly IShoppingCartUrostomBagServices _shoppingCartUrostomBagServices;

        public UrostomBagsController(IUrostomBagServices urostomBagServices, IShoppingCartUrostomBagServices shoppingCartUrostomBagServices)
        {
            _urostomBagServices = urostomBagServices;
            _shoppingCartUrostomBagServices = shoppingCartUrostomBagServices;
        }
        public IActionResult Index(int? page)
        {
            var urostomBags = _urostomBagServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(urostomBags);
        }

        [HttpGet]
        public IActionResult UrostomBagDetails(int urostomBagId)
        {
            ShoppingCartUrostomBag shoppingCartUrostomBag = new ShoppingCartUrostomBag
            {
                UrostomBag = _urostomBagServices.GetFirstOrDefault(x => x.Id == urostomBagId),
                UrostomBagId = urostomBagId,
                Count = 1
            };
            return View(shoppingCartUrostomBag);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult UrostomBagDetails(ShoppingCartUrostomBag shoppingCartUrostomBag)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartUrostomBag.ApplicationUserId = claim.Value;

            ShoppingCartUrostomBag cartFromDb = _shoppingCartUrostomBagServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.UrostomBagId == shoppingCartUrostomBag.UrostomBagId);

            if(cartFromDb == null)
            {
                _shoppingCartUrostomBagServices.Add(shoppingCartUrostomBag);

            }
            else
            {
                _shoppingCartUrostomBagServices.IncrementCount(cartFromDb, shoppingCartUrostomBag.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

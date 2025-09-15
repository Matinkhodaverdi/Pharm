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
    public class TioletsController : Controller
    {
        private readonly ITioletServices _tioletServices;
        private readonly IShoppingCartTioletServices _shoppingCartTiolet;

        public TioletsController(ITioletServices tioletServices, IShoppingCartTioletServices shoppingCartTiolet)
        {
            _tioletServices = tioletServices;
            _shoppingCartTiolet = shoppingCartTiolet;
        }
        public IActionResult Index(int? page)
        {
            var tiolets = _tioletServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(tiolets);
        }

        [HttpGet]
        public IActionResult TioletsDetails(int tioletId)
        {
            ShoppingCartTiolet shoppingCartTiolet = new ShoppingCartTiolet
            {
                Tiolet = _tioletServices.GetFirstOrDefault(x => x.Id == tioletId),
                TioletId = tioletId,
                Count = 1
            };
            return View(shoppingCartTiolet);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult TioletsDetails(ShoppingCartTiolet shoppingCartTiolet)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartTiolet.ApplicationUserId = claim.Value;

            ShoppingCartTiolet cartFromDb = _shoppingCartTiolet.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.TioletId == shoppingCartTiolet.TioletId);

            if(cartFromDb == null)
            {
                _shoppingCartTiolet.Add(shoppingCartTiolet);

            }
            else
            {
                _shoppingCartTiolet.IncrementCount(cartFromDb, shoppingCartTiolet.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class TrolliesController : Controller
    {
        private readonly ITrolleyServices _trolleyServices;
        private readonly IShoppingCartTrollyServices _shoppingCartTrolly;

        public TrolliesController(ITrolleyServices trolleyServices, IShoppingCartTrollyServices shoppingCartTrolly)
        {
            _trolleyServices = trolleyServices;
            _shoppingCartTrolly = shoppingCartTrolly;
        }
        public IActionResult Index(int? page)
        {
            var trollies = _trolleyServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(trollies);
        }

        [HttpGet]
        public IActionResult TrollyDetails(int trollyId)
        {
            ShoppingCartTrolly shoppingCartTrolly = new ShoppingCartTrolly
            {
                Trolley = _trolleyServices.GetFirstOrDefault(x => x.Id == trollyId),
                TrolleyId = trollyId,
                Count = 1
            };
            return View(shoppingCartTrolly);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult TrollyDetails(ShoppingCartTrolly shoppingCartTrolly)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartTrolly.ApplicationUserId = claim.Value;

            ShoppingCartTrolly cartFromDb = _shoppingCartTrolly.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.TrolleyId == shoppingCartTrolly.TrolleyId);

            if(cartFromDb == null)
            {
                _shoppingCartTrolly.Add(shoppingCartTrolly);

            }
            else
            {
                _shoppingCartTrolly.IncrementCount(cartFromDb, shoppingCartTrolly.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

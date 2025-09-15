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
    public class FumigationsController : Controller
    {
        private readonly IShoppingCartFumigationServices _shoppingCartFumigation;
        private readonly IFumigationServices _fumigationServices;

        public FumigationsController(IShoppingCartFumigationServices shoppingCartFumigation, IFumigationServices fumigationServices)
        {
            _shoppingCartFumigation = shoppingCartFumigation;
            _fumigationServices = fumigationServices;
        }
        public IActionResult Index(int? page)
        {
            var fumigations = _fumigationServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(fumigations);
        }

        [HttpGet]
        public IActionResult FumigationDetails(int FumigationId)
        {
            ShoppingCartFumigation shoppingCartFumigation = new ShoppingCartFumigation
            {
                Fumigation = _fumigationServices.GetFirstOrDefault(x => x.Id == FumigationId),
                FumigationId = FumigationId,
                Count = 1
            };
            return View(shoppingCartFumigation);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult FumigationDetails(ShoppingCartFumigation shoppingCartFumigation)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartFumigation.ApplicationUserId = claim.Value;

            ShoppingCartFumigation cartFromDb = _shoppingCartFumigation.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.FumigationId == shoppingCartFumigation.FumigationId);

            if(cartFromDb == null)
            {
                _shoppingCartFumigation.Add(shoppingCartFumigation);

            }
            else
            {
                _shoppingCartFumigation.IncrementCount(cartFromDb, shoppingCartFumigation.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

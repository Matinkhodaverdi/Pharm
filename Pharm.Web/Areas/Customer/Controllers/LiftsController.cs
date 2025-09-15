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
    public class LiftsController : Controller
    {
        private readonly ILiftServices _liftServices;
        private readonly IShoppingCartLiftServices _shoppingCartLift;

        public LiftsController(ILiftServices liftServices, IShoppingCartLiftServices shoppingCartLift)
        {
            _liftServices = liftServices;
            _shoppingCartLift = shoppingCartLift;
        }
        public IActionResult Index(int? page)
        {
            var lifts = _liftServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(lifts);
        }

        [HttpGet]
        public IActionResult LiftsDetails(int liftId)
        {
            ShoppingCartLift shoppingCartLift = new ShoppingCartLift
            {
                Lift = _liftServices.GetFirstOrDefault(x => x.Id == liftId),
                LiftId = liftId,
                Count = 1
            };
            return View(shoppingCartLift);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult LiftsDetails(ShoppingCartLift shoppingCartLift)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartLift.ApplicationUserId = claim.Value;

            ShoppingCartLift cartFromDb = _shoppingCartLift.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.LiftId == shoppingCartLift.LiftId);

            if(cartFromDb == null)
            {
                _shoppingCartLift.Add(shoppingCartLift);

            }
            else
            {
                _shoppingCartLift.IncrementCount(cartFromDb, shoppingCartLift.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class MollageBreathingsController : Controller
    {
        private readonly IMollageBreathingServices _mollageBreathingServices;
        private readonly IShoppingCartMollageBreathingServices _shoppingCartMollageBreathing;

        public MollageBreathingsController(IMollageBreathingServices mollageBreathingServices, IShoppingCartMollageBreathingServices shoppingCartMollageBreathing)
        {
            _mollageBreathingServices = mollageBreathingServices;
            _shoppingCartMollageBreathing = shoppingCartMollageBreathing;
        }
        public IActionResult Index(int? page)
        {
            var mollageBreathings = _mollageBreathingServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(mollageBreathings);
        }

        [HttpGet]
        public IActionResult MollageBreathingDetails(int mollageBreathingId)
        {
            ShoppingCartMollageBreathing shoppingCartMollageBreathing = new ShoppingCartMollageBreathing
            {
                MollageBreathing = _mollageBreathingServices.GetFirstOrDefault(x => x.Id == mollageBreathingId),
                MollageBreathingId = mollageBreathingId,
                Count = 1
            };
            return View(shoppingCartMollageBreathing);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult MollageBreathingDetails(ShoppingCartMollageBreathing shoppingCartMollageBreathing)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartMollageBreathing.ApplicationUserId = claim.Value;

            ShoppingCartMollageBreathing cartFromDb = _shoppingCartMollageBreathing.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.MollageBreathingId == shoppingCartMollageBreathing.MollageBreathingId);

            if(cartFromDb == null)
            {
                _shoppingCartMollageBreathing.Add(shoppingCartMollageBreathing);

            }
            else
            {
                _shoppingCartMollageBreathing.IncrementCount(cartFromDb, shoppingCartMollageBreathing.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class MicroneedlingPensController : Controller
    {
        private readonly IMicroneedlingPenServices _microneedlingPenServices;
        private readonly IShoppingCartMicroneedlingPenServices _shoppingCartMicroneedlingPenServices;

        public MicroneedlingPensController(IMicroneedlingPenServices microneedlingPenServices, IShoppingCartMicroneedlingPenServices shoppingCartMicroneedlingPenServices)
        {
            _microneedlingPenServices = microneedlingPenServices;
            _shoppingCartMicroneedlingPenServices = shoppingCartMicroneedlingPenServices;
        }
        public IActionResult Index(int? page)
        {
            var microneedlingPens = _microneedlingPenServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(microneedlingPens);
        }

        [HttpGet]
        public IActionResult MicroneedlingPenDetails(int microneedlingPenId)
        {
            ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen = new ShoppingCartMicroneedlingPen
            {
                MicroneedlingPen = _microneedlingPenServices.GetFirstOrDefault(x => x.Id == microneedlingPenId),
                MicroneedlingPenId = microneedlingPenId,
                Count = 1
            };
            return View(shoppingCartMicroneedlingPen);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult MicroneedlingPenDetails(ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartMicroneedlingPen.ApplicationUserId = claim.Value;

            ShoppingCartMicroneedlingPen cartFromDb = _shoppingCartMicroneedlingPenServices.GetFirstOrDefault(x =>
            x.ApplicationUserId == claim.Value && x.MicroneedlingPenId == shoppingCartMicroneedlingPen.MicroneedlingPenId);

            if(cartFromDb == null)
            {
                _shoppingCartMicroneedlingPenServices.Add(shoppingCartMicroneedlingPen);

            }
            else
            {
                _shoppingCartMicroneedlingPenServices.IncrementCount(cartFromDb, shoppingCartMicroneedlingPen.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

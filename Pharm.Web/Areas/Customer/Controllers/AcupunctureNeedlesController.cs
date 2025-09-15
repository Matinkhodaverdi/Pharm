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
    public class AcupunctureNeedlesController : Controller
    {
        private readonly IAcupunctureNeedleServices _acupunctureNeedleServices;
        private readonly IShoppingCartAcupunctureNeedleServices _shoppingCartAcupunctureNeedleServices;

        public AcupunctureNeedlesController(IAcupunctureNeedleServices acupunctureNeedleServices, IShoppingCartAcupunctureNeedleServices shoppingCartAcupunctureNeedleServices)
        {
            _acupunctureNeedleServices = acupunctureNeedleServices;
            _shoppingCartAcupunctureNeedleServices = shoppingCartAcupunctureNeedleServices;
        }
        public IActionResult Index(int? page)
        {
            var acupunctureNeedles = _acupunctureNeedleServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(acupunctureNeedles);
        }

        [HttpGet]
        public IActionResult AcupunctureNeedleDetails(int acupunctureNeedleId)
        {
            ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle = new ShoppingCartAcupunctureNeedle
            {
                AcupunctureNeedle = _acupunctureNeedleServices.GetFirstOrDefault(x => x.Id == acupunctureNeedleId),
                AcupunctureNeedleId = acupunctureNeedleId,
                Count = 1
            };
            return View(shoppingCartAcupunctureNeedle);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult AcupunctureNeedleDetails(ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartAcupunctureNeedle.ApplicationUserId = claim.Value;

            ShoppingCartAcupunctureNeedle cartFromDb = _shoppingCartAcupunctureNeedleServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.AcupunctureNeedleId == shoppingCartAcupunctureNeedle.AcupunctureNeedleId);

            if(cartFromDb == null)
            {
                _shoppingCartAcupunctureNeedleServices.Add(shoppingCartAcupunctureNeedle);

            }
            else
            {
                _shoppingCartAcupunctureNeedleServices.IncrementCount(cartFromDb, shoppingCartAcupunctureNeedle.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

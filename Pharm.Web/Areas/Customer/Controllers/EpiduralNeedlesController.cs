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
    public class EpiduralNeedlesController : Controller
    {
        private readonly IEpiduralNeedleServices _epiduralNeedleServices;
        private readonly IShoppingCartEpiduralNeedleServices _shoppingCartEpiduralNeedleServices;

        public EpiduralNeedlesController(IEpiduralNeedleServices epiduralNeedleServices, IShoppingCartEpiduralNeedleServices shoppingCartEpiduralNeedleServices)
        {
            _epiduralNeedleServices = epiduralNeedleServices;
            _shoppingCartEpiduralNeedleServices = shoppingCartEpiduralNeedleServices;
        }
        public IActionResult Index(int? page)
        {
            var epiduralNeedles = _epiduralNeedleServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(epiduralNeedles);
        }

        [HttpGet]
        public IActionResult EpiduralNeedleDetails(int epiduralNeedleId)
        {
            ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle = new ShoppingCartEpiduralNeedle
            {
                EpiduralNeedle = _epiduralNeedleServices.GetFirstOrDefault(x => x.Id == epiduralNeedleId),
                EpiduralNeedleId = epiduralNeedleId,
                Count = 1
            };
            return View(shoppingCartEpiduralNeedle);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult EpiduralNeedleDetails(ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartEpiduralNeedle.ApplicationUserId = claim.Value;

            ShoppingCartEpiduralNeedle cartFromDb = _shoppingCartEpiduralNeedleServices.GetFirstOrDefault(x =>
            x.ApplicationUserId == claim.Value && x.EpiduralNeedleId == shoppingCartEpiduralNeedle.EpiduralNeedleId);

            if(cartFromDb == null)
            {
                _shoppingCartEpiduralNeedleServices.Add(shoppingCartEpiduralNeedle);

            }
            else
            {
                _shoppingCartEpiduralNeedleServices.IncrementCount(cartFromDb, shoppingCartEpiduralNeedle.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

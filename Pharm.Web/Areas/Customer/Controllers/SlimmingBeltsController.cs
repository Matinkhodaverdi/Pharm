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
    public class SlimmingBeltsController : Controller
    {
        private readonly ISlimmingBeltServices _slimmingBeltServices;
        private readonly IShoppingCartSlimmingBeltsServices _shoppingCartSlimmingBelts;

        public SlimmingBeltsController(ISlimmingBeltServices slimmingBeltServices, IShoppingCartSlimmingBeltsServices shoppingCartSlimmingBelts)
        {
            _slimmingBeltServices = slimmingBeltServices;
            _shoppingCartSlimmingBelts = shoppingCartSlimmingBelts;
        }
        public IActionResult Index(int? page)
        {
            var slimmingBelts = _slimmingBeltServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(slimmingBelts);
        }

        [HttpGet]
        public IActionResult SlimmingBeltDetails(int slimmingBeltId)
        {
            ShoppingCartSlimmingBelts shoppingCartSlimmingBelt = new ShoppingCartSlimmingBelts
            {
                SlimmingBelt = _slimmingBeltServices.GetFirstOrDefault(x => x.Id == slimmingBeltId),
                SlimmingBeltId = slimmingBeltId,
                Count = 1
            };
            return View(shoppingCartSlimmingBelt);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult SlimmingBeltDetails(ShoppingCartSlimmingBelts shoppingCartSlimmingBelt)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartSlimmingBelt.ApplicationUserId = claim.Value;

            ShoppingCartSlimmingBelts cartFromDb = _shoppingCartSlimmingBelts.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.SlimmingBeltId == shoppingCartSlimmingBelt.SlimmingBeltId);

            if(cartFromDb == null)
            {
                _shoppingCartSlimmingBelts.Add(shoppingCartSlimmingBelt);

            }
            else
            {
                _shoppingCartSlimmingBelts.IncrementCount(cartFromDb, shoppingCartSlimmingBelt.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

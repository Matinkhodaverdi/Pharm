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
    public class PhysiotherapiesController : Controller
    {
        private readonly IPhysiotherapyServices _physiotherapyServices;
        private readonly IShoppingCartPhysiotherapyServices _shoppingCartPhysiotherapy;

        public PhysiotherapiesController(IPhysiotherapyServices physiotherapyServices, IShoppingCartPhysiotherapyServices shoppingCartPhysiotherapy)
        {
            _physiotherapyServices = physiotherapyServices;
            _shoppingCartPhysiotherapy = shoppingCartPhysiotherapy;
        }
        public IActionResult Index(int? page)
        {
            var Physiotherapies = _physiotherapyServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(Physiotherapies);
        }

        [HttpGet]
        public IActionResult PhysiotherapiesDetails(int physiotherapyId)
        {
            ShoppingCartPhysiotherapy shoppingCartPhysiotherapy = new ShoppingCartPhysiotherapy
            {
                Physiotherapy = _physiotherapyServices.GetFirstOrDefault(x => x.Id == physiotherapyId),
                PhysiotherapyId = physiotherapyId,
                Count = 1
            };
            return View(shoppingCartPhysiotherapy);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult PhysiotherapiesDetails(ShoppingCartPhysiotherapy shoppingCartPhysiotherapy)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartPhysiotherapy.ApplicationUserId = claim.Value;

            ShoppingCartPhysiotherapy cartFromDb = _shoppingCartPhysiotherapy.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.PhysiotherapyId == shoppingCartPhysiotherapy.PhysiotherapyId);

            if(cartFromDb == null)
            {
                _shoppingCartPhysiotherapy.Add(shoppingCartPhysiotherapy);

            }
            else
            {
                _shoppingCartPhysiotherapy.IncrementCount(cartFromDb, shoppingCartPhysiotherapy.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

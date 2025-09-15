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
    public class SurgicalBrasController : Controller
    {
        private readonly ISurgicalBraServices _surgicalBraServices;
        private readonly IShoppingCartSurgicalBraServices _shoppingCartSurgicalBraServices;

        public SurgicalBrasController(ISurgicalBraServices surgicalBraServices, IShoppingCartSurgicalBraServices shoppingCartSurgicalBraServices)
        {
            _surgicalBraServices = surgicalBraServices;
            _shoppingCartSurgicalBraServices = shoppingCartSurgicalBraServices;
        }
        public IActionResult Index(int? page)
        {
            var surgicalBras = _surgicalBraServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(surgicalBras);
        }

        [HttpGet]
        public IActionResult SurgicalBraDetails(int surgicalBraId)
        {
            ShoppingCartSurgicalBra shoppingCartSurgicalBra = new ShoppingCartSurgicalBra
            {
                SurgicalBra = _surgicalBraServices.GetFirstOrDefault(x => x.Id == surgicalBraId),
                SurgicalBraId = surgicalBraId,
                Count = 1
            };
            return View(shoppingCartSurgicalBra);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult SurgicalBraDetails(ShoppingCartSurgicalBra shoppingCartSurgicalBra)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartSurgicalBra.ApplicationUserId = claim.Value;

            ShoppingCartSurgicalBra cartFromDb = _shoppingCartSurgicalBraServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.SurgicalBraId == shoppingCartSurgicalBra.SurgicalBraId);

            if(cartFromDb == null)
            {
                _shoppingCartSurgicalBraServices.Add(shoppingCartSurgicalBra);

            }
            else
            {
                _shoppingCartSurgicalBraServices.IncrementCount(cartFromDb, shoppingCartSurgicalBra.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

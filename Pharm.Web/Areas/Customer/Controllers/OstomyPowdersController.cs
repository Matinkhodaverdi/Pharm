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
    public class OstomyPowdersController : Controller
    {
        private readonly IOstomyPowderServices ostomyPowderServices;
        private readonly IShoppingCartOstomyPowderServices _shoppingCartOstomyPowderServices;

        public OstomyPowdersController(IOstomyPowderServices ostomyPowderServices, IShoppingCartOstomyPowderServices shoppingCartOstomyPowderServices)
        {
            ostomyPowderServices = ostomyPowderServices;
            _shoppingCartOstomyPowderServices = shoppingCartOstomyPowderServices;
        }
        public IActionResult Index(int? page)
        {
            var ostomyPowders = ostomyPowderServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPowders);
        }

        [HttpGet]
        public IActionResult OstomyPowderDetails(int ostomyPowderId)
        {
            ShoppingCartOstomyPowder shoppingCartOstomyPowder = new ShoppingCartOstomyPowder
            {
                OstomyPowder = ostomyPowderServices.GetFirstOrDefault(x => x.Id == ostomyPowderId),
                OstomyPowderId = ostomyPowderId,
                Count = 1
            };
            return View(shoppingCartOstomyPowder);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult OstomyPowderDetails(ShoppingCartOstomyPowder shoppingCartOstomyPowder)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartOstomyPowder.ApplicationUserId = claim.Value;

            ShoppingCartOstomyPowder cartFromDb = _shoppingCartOstomyPowderServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.OstomyPowderId == shoppingCartOstomyPowder.OstomyPowderId);

            if(cartFromDb == null)
            {
                _shoppingCartOstomyPowderServices.Add(shoppingCartOstomyPowder);

            }
            else
            {
                _shoppingCartOstomyPowderServices.IncrementCount(cartFromDb, shoppingCartOstomyPowder.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

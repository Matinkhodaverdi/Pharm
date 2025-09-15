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
    public class WashingSetsController : Controller
    {
        private readonly IWashingSetServices _washingSetServices;
        private readonly IShoppingCartWashingSetServices _shoppingCartWashingSetServices;

        public WashingSetsController(IWashingSetServices washingSetServices, IShoppingCartWashingSetServices shoppingCartWashingSetServices)
        {
            _washingSetServices = washingSetServices;
            _shoppingCartWashingSetServices = shoppingCartWashingSetServices;
        }
        public IActionResult Index(int? page)
        {
            var washingSets = _washingSetServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(washingSets);
        }

        [HttpGet]
        public IActionResult WashingSetDetails(int washingSetId)
        {
            ShoppingCartWashingSet shoppingCartWashingSet = new ShoppingCartWashingSet
            {
                WashingSet = _washingSetServices.GetFirstOrDefault(x => x.Id == washingSetId),
                WashingSetId = washingSetId,
                Count = 1
            };
            return View(shoppingCartWashingSet);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult WashingSetDetails(ShoppingCartWashingSet shoppingCartWashingSet)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartWashingSet.ApplicationUserId = claim.Value;

            ShoppingCartWashingSet cartFromDb = _shoppingCartWashingSetServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.WashingSetId == shoppingCartWashingSet.WashingSetId);

            if(cartFromDb == null)
            {
                _shoppingCartWashingSetServices.Add(shoppingCartWashingSet);

            }
            else
            {
                _shoppingCartWashingSetServices.IncrementCount(cartFromDb, shoppingCartWashingSet.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

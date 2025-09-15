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
    public class WheelchairsController : Controller
    {
        private readonly IWheelchairServices _wheelchairServices;
        private readonly IShoppingCartWheelchairServices _shoppingCartWheelchair;

        public WheelchairsController(IWheelchairServices wheelchairServices, IShoppingCartWheelchairServices shoppingCartWheelchair)
        {
            _wheelchairServices = wheelchairServices;
            _shoppingCartWheelchair = shoppingCartWheelchair;
        }
        public IActionResult Index(int? page)
        {
            var wheelchairs = _wheelchairServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(wheelchairs);
        }

        [HttpGet]
        public IActionResult WheelchairDetails(int WheelchairId)
        {
            ShoppingCartWheelchair shoppingCartWheelchair = new ShoppingCartWheelchair
            {
                Wheelchair = _wheelchairServices.GetFirstOrDefault(x => x.Id == WheelchairId),
                WheelchairId = WheelchairId,
                Count = 1
            };
            return View(shoppingCartWheelchair);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult WheelchairDetails(ShoppingCartWheelchair shoppingCartWheelchair)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartWheelchair.ApplicationUserId = claim.Value;

            ShoppingCartWheelchair cartFromDb = _shoppingCartWheelchair.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.WheelchairId == shoppingCartWheelchair.WheelchairId);

            if(cartFromDb == null)
            {
                _shoppingCartWheelchair.Add(shoppingCartWheelchair);

            }
            else
            {
                _shoppingCartWheelchair.IncrementCount(cartFromDb, shoppingCartWheelchair.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

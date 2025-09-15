using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models;
using Pharm.Models.Models.ShoppingCart;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class PurificationsController : Controller
    {
        private readonly IShoppingCartPurificationServices _shoppingCartPurification;
        private readonly IPurificationServices _purificationServices;

        public PurificationsController(IShoppingCartPurificationServices shoppingCartPurification,IPurificationServices purificationServices)
        {
            _shoppingCartPurification = shoppingCartPurification;
            _purificationServices = purificationServices;
        }
        public IActionResult Index(int? page)
        {
            var purifications = _purificationServices.GetAll().ToPagedList(page ?? 1,10);
            return View(purifications);
        }


        public IActionResult PurificationDetails(int PurificationId)
        {
            ShoppingCartPurification shoppingCartPurification = new ShoppingCartPurification
            {
                Purification = _purificationServices.GetFirstOrDefault(x => x.Id == PurificationId),
                PurificationId = PurificationId,
                Count = 1
            };
            return View(shoppingCartPurification);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult PurificationDetails(ShoppingCartPurification shoppingCartPurification)
        {
           var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartPurification.ApplicationUserId = claim.Value;

            ShoppingCartPurification cartFromDb = _shoppingCartPurification.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.PurificationId == shoppingCartPurification.PurificationId);

            if(cartFromDb == null)
            {
                _shoppingCartPurification.Add(shoppingCartPurification);
            }
            else
            {
                _shoppingCartPurification.IncrementCount(cartFromDb, shoppingCartPurification.Count);
            }
            return RedirectToAction("Index");
        }
    }
}

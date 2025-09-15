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
    public class NitrilesController : Controller
    {
        private readonly INitrileServices _nitrileServices;
        private readonly IShoppingCartNitrileServices _shoppingCartNitrileServices;

        public NitrilesController(INitrileServices nitrileServices, IShoppingCartNitrileServices shoppingCartNitrileServices)
        {
            _nitrileServices = nitrileServices;
            _shoppingCartNitrileServices = shoppingCartNitrileServices;
        }
        public IActionResult Index(int? page)
        {
            var nitriles = _nitrileServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(nitriles);
        }

        [HttpGet]
        public IActionResult NitrileDetails(int nitrileId)
        {
            ShoppingCartNitrile shoppingCartNitrile = new ShoppingCartNitrile
            {
                Nitrile = _nitrileServices.GetFirstOrDefault(x => x.Id == nitrileId),
                NitrileId = nitrileId,
                Count = 1
            };
            return View(shoppingCartNitrile);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult NitrileDetails(ShoppingCartNitrile shoppingCartNitrile)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartNitrile.ApplicationUserId = claim.Value;

            ShoppingCartNitrile cartFromDb = _shoppingCartNitrileServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.NitrileId == shoppingCartNitrile.NitrileId);

            if(cartFromDb == null)
            {
                _shoppingCartNitrileServices.Add(shoppingCartNitrile);

            }
            else
            {
                _shoppingCartNitrileServices.IncrementCount(cartFromDb, shoppingCartNitrile.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

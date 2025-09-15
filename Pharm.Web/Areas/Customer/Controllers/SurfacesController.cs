using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class SurfacesController : Controller
    {
        private readonly IShoppingCartSurfaceServices _shoppingCartSurfaceServices;
        private readonly ISurfaceServices _surfaceServices;

        public SurfacesController(IShoppingCartSurfaceServices shoppingCartSurfaceServices,ISurfaceServices surfaceServices)
        {
            _shoppingCartSurfaceServices = shoppingCartSurfaceServices;
            _surfaceServices = surfaceServices;
        }


        public IActionResult Index(int? page)
        {
            var surfaces = _surfaceServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(surfaces);
        }

        [HttpGet]
        public IActionResult SurfaceDetails(int surfaceId)
        {
            ShoppingCartSurface shoppingCartSurface = new ShoppingCartSurface
            {
                Surface = _surfaceServices.GetFirstOrDefault(x => x.Id == surfaceId),
                SurfaceId = surfaceId,
                Count = 1
            };
            return View(shoppingCartSurface);
        }

        [HttpPost]
        public IActionResult SurfaceDetails(ShoppingCartSurface shoppingCartSurface)
        {
           var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartSurface.ApplicationUserId = claim.Value;

            ShoppingCartSurface cartFromDb = _shoppingCartSurfaceServices.GetFirstOrDefault(x=> x.ApplicationUserId == claim.Value &&
            x.SurfaceId == shoppingCartSurface.SurfaceId);
            if(cartFromDb == null)
            {
                _shoppingCartSurfaceServices.Add(shoppingCartSurface);
            }
            else
            {
                _shoppingCartSurfaceServices.IncrementCount(cartFromDb, shoppingCartSurface.Count);
            }

            return RedirectToAction("Index");
        }
    }
}

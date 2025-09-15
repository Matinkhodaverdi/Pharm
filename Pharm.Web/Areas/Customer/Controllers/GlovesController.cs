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
    public class GlovesController : Controller
    {
        private readonly IGloveServices _gloveServices;
        private readonly IShoppingCartGloveServices _shoppingCartGloveServices;

        public GlovesController(IGloveServices gloveServices, IShoppingCartGloveServices shoppingCartGloveServices)
        {
            _gloveServices = gloveServices;
            _shoppingCartGloveServices = shoppingCartGloveServices;
        }
        public IActionResult Index(int? page)
        {
            var gloves = _gloveServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(gloves);
        }

        [HttpGet]
        public IActionResult GloveDetails(int gloveId)
        {
            ShoppingCartGlove shoppingCartGlove = new ShoppingCartGlove
            {
                Glove = _gloveServices.GetFirstOrDefault(x => x.Id == gloveId),
                GloveId = gloveId,
                Count = 1
            };
            return View(shoppingCartGlove);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult GloveDetails(ShoppingCartGlove shoppingCartGlove)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartGlove.ApplicationUserId = claim.Value;

            ShoppingCartGlove cartFromDb = _shoppingCartGloveServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.GloveId == shoppingCartGlove.GloveId);

            if(cartFromDb == null)
            {
                _shoppingCartGloveServices.Add(shoppingCartGlove);

            }
            else
            {
                _shoppingCartGloveServices.IncrementCount(cartFromDb, shoppingCartGlove.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

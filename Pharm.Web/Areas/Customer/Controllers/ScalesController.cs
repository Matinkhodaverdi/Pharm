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
    public class ScalesController : Controller
    {
        private readonly IScaleServices _scaleServices;
        private readonly IShoppingCartScaleServices _shoppingCartScale;

        public ScalesController(IScaleServices scaleServices, IShoppingCartScaleServices shoppingCartScale)
        {
            _scaleServices = scaleServices;
            _shoppingCartScale = shoppingCartScale;
        }
        public IActionResult Index(int? page)
        {
            var scales = _scaleServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(scales);
        }

        [HttpGet]
        public IActionResult ScaleDetails(int scaleId)
        {
            ShoppingCartScale shoppingCartScale = new ShoppingCartScale
            {
                Scale = _scaleServices.GetFirstOrDefault(x => x.Id == scaleId),
                ScaleId = scaleId,
                Count = 1
            };
            return View(shoppingCartScale);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult ScaleDetails(ShoppingCartScale shoppingCartScale)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartScale.ApplicationUserId = claim.Value;

            ShoppingCartScale cartFromDb = _shoppingCartScale.GetFirstOrDefault(x =>x.ApplicationUserId == claim.Value && x.ScaleId == shoppingCartScale.ScaleId);

            if(cartFromDb == null)
            {
                _shoppingCartScale.Add(shoppingCartScale);

            }
            else
            {
                _shoppingCartScale.IncrementCount(cartFromDb, shoppingCartScale.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

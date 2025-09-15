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
    public class EyeMollagesController : Controller
    {
        private readonly IShoppingCartEyeMollageServices _shoppingCartEyeMollageServices;
        private readonly IEyeMollageServices _eyeMollageServices;

        public EyeMollagesController(IShoppingCartEyeMollageServices shoppingCartEyeMollageServices, IEyeMollageServices eyeMollageServices)
        {
            _shoppingCartEyeMollageServices = shoppingCartEyeMollageServices;
            _eyeMollageServices = eyeMollageServices;
        }
        public IActionResult Index(int? page)
        {
            var eyeMollages = _eyeMollageServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(eyeMollages);
        }

        [HttpGet]
        public IActionResult EyeMollageDetails(int eyeMollageId)
        {
            ShoppingCartEyeMollage shoppingCartEyeMollage = new ShoppingCartEyeMollage
            {
                EyeMollage = _eyeMollageServices.GetFirstOrDefault(x => x.Id == eyeMollageId),
                EyeMollageId = eyeMollageId,
                Count = 1
            };
            return View(shoppingCartEyeMollage);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult EyeMollageDetails(ShoppingCartEyeMollage shoppingCartEyeMollage)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartEyeMollage.ApplicationUserId = claim.Value;

            ShoppingCartEyeMollage cartFromDb = _shoppingCartEyeMollageServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.EyeMollageId == shoppingCartEyeMollage.EyeMollageId);

            if(cartFromDb == null)
            {
                _shoppingCartEyeMollageServices.Add(shoppingCartEyeMollage);

            }
            else
            {
                _shoppingCartEyeMollageServices.IncrementCount(cartFromDb, shoppingCartEyeMollage.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

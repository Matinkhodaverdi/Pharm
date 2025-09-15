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
    public class MuscleMollagesController : Controller
    {
        private readonly IMuscleMollageServices _muscleMollageServices;
        private readonly IShoppingCartMuscleMollageServices _shoppingCartMuscleMollage;

        public MuscleMollagesController(IMuscleMollageServices muscleMollageServices, IShoppingCartMuscleMollageServices shoppingCartMuscleMollage)
        {
            _muscleMollageServices = muscleMollageServices;
            _shoppingCartMuscleMollage = shoppingCartMuscleMollage;
        }
        public IActionResult Index(int? page)
        {
            var MuscleMollages = _muscleMollageServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(MuscleMollages);
        }

        [HttpGet]
        public IActionResult MuscleMollageDetails(int muscleMollageId)
        {
            ShoppingCartMuscleMollage shoppingCartMuscleMollage = new ShoppingCartMuscleMollage
            {
                MuscleMollage = _muscleMollageServices.GetFirstOrDefault(x => x.Id == muscleMollageId),
                MuscleMollageId = muscleMollageId,
                Count = 1
            };
            return View(shoppingCartMuscleMollage);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult MuscleMollageDetails(ShoppingCartMuscleMollage shoppingCartMuscleMollage)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartMuscleMollage.ApplicationUserId = claim.Value;

            ShoppingCartMuscleMollage cartFromDb = _shoppingCartMuscleMollage.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.MuscleMollageId == shoppingCartMuscleMollage.MuscleMollageId);

            if(cartFromDb == null)
            {
                _shoppingCartMuscleMollage.Add(shoppingCartMuscleMollage);

            }
            else
            {
                _shoppingCartMuscleMollage.IncrementCount(cartFromDb, shoppingCartMuscleMollage.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

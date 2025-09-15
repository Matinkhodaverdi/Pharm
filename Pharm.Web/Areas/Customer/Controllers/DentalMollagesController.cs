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
    public class DentalMollagesController : Controller
    {
        private readonly IDentalMollageServices _dentalMollageServices;
        private readonly IShoppingCartDentalMollageServices _shoppingCartDentalMollage;

        public DentalMollagesController(IDentalMollageServices dentalMollageServices, IShoppingCartDentalMollageServices shoppingCartDentalMollage)
        {
            _dentalMollageServices = dentalMollageServices;
            _shoppingCartDentalMollage = shoppingCartDentalMollage;
        }
        public IActionResult Index(int? page)
        {
            var dentalMollages = _dentalMollageServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(dentalMollages);
        }

        [HttpGet]
        public IActionResult DentalMollageDetails(int dentalMollageId)
        {
            ShoppingCartDentalMollage shoppingCartDentalMollage = new ShoppingCartDentalMollage
            {
                DentalMollage = _dentalMollageServices.GetFirstOrDefault(x => x.Id == dentalMollageId),
                DentalMollageId = dentalMollageId,
                Count = 1
            };
            return View(shoppingCartDentalMollage);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult DentalMollageDetails(ShoppingCartDentalMollage shoppingCartDentalMollage)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartDentalMollage.ApplicationUserId = claim.Value;

            ShoppingCartDentalMollage cartFromDb = _shoppingCartDentalMollage.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.DentalMollageId == shoppingCartDentalMollage.DentalMollageId);

            if(cartFromDb == null)
            {
                _shoppingCartDentalMollage.Add(shoppingCartDentalMollage);

            }
            else
            {
                _shoppingCartDentalMollage.IncrementCount(cartFromDb, shoppingCartDentalMollage.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

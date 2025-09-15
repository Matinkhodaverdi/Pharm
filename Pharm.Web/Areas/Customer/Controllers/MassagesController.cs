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
    public class MassagesController : Controller
    {
        private readonly IMassageServices _massageServices;
        private readonly IShoppingCartMassageServices _shoppingCartMassageServices;

        public MassagesController(IMassageServices massageServices, IShoppingCartMassageServices shoppingCartMassageServices)
        {
            _massageServices = massageServices;
            _shoppingCartMassageServices = shoppingCartMassageServices;
        }
        public IActionResult Index(int? page)
        {
            var massages = _massageServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(massages);
        }

        [HttpGet]
        public IActionResult MassageDetails(int massageId)
        {
            ShoppingCartMassage shoppingCartMassage = new ShoppingCartMassage
            {
                Massage = _massageServices.GetFirstOrDefault(x => x.Id == massageId),
                MassageId = massageId,
                Count = 1
            };
            return View(shoppingCartMassage);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult MassageDetails(ShoppingCartMassage shoppingCartMassage)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartMassage.ApplicationUserId = claim.Value;

            ShoppingCartMassage cartFromDb = _shoppingCartMassageServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.MassageId == shoppingCartMassage.MassageId);

            if(cartFromDb == null)
            {
                _shoppingCartMassageServices.Add(shoppingCartMassage);

            }
            else
            {
                _shoppingCartMassageServices.IncrementCount(cartFromDb, shoppingCartMassage.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

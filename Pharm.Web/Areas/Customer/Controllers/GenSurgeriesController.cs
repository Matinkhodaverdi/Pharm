using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.DataAccess.Services;
using Pharm.Models.Models.ShoppingCart;
using Pharm.Models.ViewModels.DetailsViewModel;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class GenSurgeriesController : Controller
    {
        private readonly IGenSurgeryServices _genSurgeryServices;
        private readonly IShoppingCartGenSurgerieServices _shoppingCartGenSurgerie;

        public GenSurgeriesController(IGenSurgeryServices genSurgeryServices, IShoppingCartGenSurgerieServices shoppingCartGenSurgerie)
        {
            _genSurgeryServices = genSurgeryServices;
            _shoppingCartGenSurgerie = shoppingCartGenSurgerie;
        }
        public IActionResult Index(int? page)
        {
            var genSurgerys = _genSurgeryServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(genSurgerys);
        }

        [HttpGet]
        public IActionResult GenSurgeriesDetails(int genSurgeryId)
        {
            ShoppingCartGenSurgerie shoppingCartGenSurgerie = new ShoppingCartGenSurgerie
            {
                GenSurgery = _genSurgeryServices.GetFirstOrDefault(x => x.Id == genSurgeryId),
                GenSurgeryId = genSurgeryId,
                Count = 1
            };
            return View(shoppingCartGenSurgerie);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult GenSurgeriesDetails(ShoppingCartGenSurgerie shoppingCartGenSurgerie)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartGenSurgerie.ApplicationUserId = claim.Value;

            ShoppingCartGenSurgerie cartFromDb = _shoppingCartGenSurgerie.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.GenSurgeryId == shoppingCartGenSurgerie.GenSurgeryId);

            if(cartFromDb == null)
            {
                _shoppingCartGenSurgerie.Add(shoppingCartGenSurgerie);

            }
            else
            {
                _shoppingCartGenSurgerie.IncrementCount(cartFromDb, shoppingCartGenSurgerie.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

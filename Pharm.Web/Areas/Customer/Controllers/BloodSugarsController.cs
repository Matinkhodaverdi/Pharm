using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models;
using Pharm.Models.Models.ShoppingCart;
using Pharm.Models.ViewModels.ShoppingCartVM;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class BloodSugarsController : Controller
    {
        private readonly IShoppingCartBloodSugarServices _shoppingCartBloodSugar;
        private readonly IBloodSugarServices _bloodSugarServices;

        public BloodSugarsController(IShoppingCartBloodSugarServices shoppingCartBloodSugar,IBloodSugarServices bloodSugarServices)
        {
            _shoppingCartBloodSugar = shoppingCartBloodSugar;
            _bloodSugarServices = bloodSugarServices;
        }
        public IActionResult Index(int? page)
        {
            var bloodSugars = _bloodSugarServices.GetAll().ToPagedList(page ?? 1,10);
            return View(bloodSugars);
        }


        public IActionResult BloodSugerDetails(int bloodSugerId)
        {
            ShoppingCartBloodSugar shoppingCartBloodSugar = new ShoppingCartBloodSugar
            {
                BloodSugar = _bloodSugarServices.GetFirstOrDefault(x => x.Id == bloodSugerId),
                BloodSugarId = bloodSugerId,
                Count = 1
            };
            return View(shoppingCartBloodSugar);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult BloodSugerDetails(ShoppingCartBloodSugar shoppingCartBloodSugar)
        {
           var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartBloodSugar.ApplicationUserId = claim.Value;

            ShoppingCartBloodSugar cartFromDb = _shoppingCartBloodSugar.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.BloodSugarId == shoppingCartBloodSugar.BloodSugarId);

            if(cartFromDb == null)
            {
                _shoppingCartBloodSugar.Add(shoppingCartBloodSugar);
            }
            else
            {
                _shoppingCartBloodSugar.IncrementCount(cartFromDb, shoppingCartBloodSugar.Count);
            }
            return RedirectToAction("Index");
        }
    }
}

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
    public class AbslangsController : Controller
    {
        private readonly IAbslangServices _abslangServices;
        private readonly IShoppingCartAbslangServices _shoppingCartAbslangServices;

        public AbslangsController(IAbslangServices abslangServices, IShoppingCartAbslangServices shoppingCartAbslangServices)
        {
            _abslangServices = abslangServices;
            _shoppingCartAbslangServices = shoppingCartAbslangServices;
        }
        public IActionResult Index(int? page)
        {
            var abslangs = _abslangServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(abslangs);
        }

        [HttpGet]
        public IActionResult AbslangDetails(int abslangId)
        {
            ShoppingCartAbslang shoppingCartAbslang = new ShoppingCartAbslang
            {
                Abslang = _abslangServices.GetFirstOrDefault(x => x.Id == abslangId),
                AbslangId = abslangId,
                Count = 1
            };
            return View(shoppingCartAbslang);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult AbslangDetails(ShoppingCartAbslang shoppingCartAbslang)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartAbslang.ApplicationUserId = claim.Value;

            ShoppingCartAbslang cartFromDb = _shoppingCartAbslangServices.GetFirstOrDefault(
                x => x.ApplicationUserId == claim.Value && x.AbslangId == shoppingCartAbslang.AbslangId);

            if(cartFromDb == null)
            {
                _shoppingCartAbslangServices.Add(shoppingCartAbslang);

            }
            else
            {
                _shoppingCartAbslangServices.IncrementCount(cartFromDb, shoppingCartAbslang.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

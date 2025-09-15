using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using Pharm.Models.ViewModels.DetailsViewModel;
using Pharm.Models.ViewModels.ShoppingCartVM;
using System.Security.Claims;
using X.PagedList;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProsthesiseController : Controller
    {
        private readonly IProsthesisServices _prosthesisServices;
        private readonly IShoppingCartProsthesiseServices _shoppingCartProsthesiseServices;

        public ProsthesiseController(IProsthesisServices prosthesisServices, IShoppingCartProsthesiseServices shoppingCartProsthesiseServices)
        {
            _prosthesisServices = prosthesisServices;
            _shoppingCartProsthesiseServices = shoppingCartProsthesiseServices;
        }
        public IActionResult Index(int? page)
        {
            var Prosthesise = _prosthesisServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(Prosthesise);
        }

        [HttpGet]
        public IActionResult ProsthesisDetails(int prosthesisId)
        {
            ShoppingCartProsthesise shoppingCartProsthesise = new ShoppingCartProsthesise
            {
                Prosthesis = _prosthesisServices.GetFirstOrDefault(x => x.Id == prosthesisId),
                ProsthesisId = prosthesisId,
                Count = 1
            };
            return View(shoppingCartProsthesise);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult ProsthesisDetails(ShoppingCartProsthesise shoppingCartProsthesise)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartProsthesise.ApplicationUserId = claim.Value;

            ShoppingCartProsthesise cartFromDb = _shoppingCartProsthesiseServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.ProsthesisId == shoppingCartProsthesise.ProsthesisId);

            if(cartFromDb == null)
            {
                _shoppingCartProsthesiseServices.Add(shoppingCartProsthesise);

            }
            else
            {
                _shoppingCartProsthesiseServices.IncrementCount(cartFromDb, shoppingCartProsthesise.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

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
    public class OstomyPastesController : Controller
    {
        private readonly IOstomyPasteServices _ostomyPasteServices;
        private readonly IShoppingCartOstomyPasteServices _shoppingCartOstomyPasteServices;

        public OstomyPastesController(IOstomyPasteServices ostomyPasteServices, IShoppingCartOstomyPasteServices shoppingCartOstomyPasteServices)
        {
            _ostomyPasteServices = ostomyPasteServices;
            _shoppingCartOstomyPasteServices = shoppingCartOstomyPasteServices;
        }
        public IActionResult Index(int? page)
        {
            var ostomyPastes = _ostomyPasteServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPastes);
        }

        [HttpGet]
        public IActionResult OstomyPasteDetails(int ostomyPasteId)
        {
            ShoppingCartOstomyPaste shoppingCartOstomyPaste = new ShoppingCartOstomyPaste
            {
                OstomyPaste = _ostomyPasteServices.GetFirstOrDefault(x => x.Id == ostomyPasteId),
                OstomyPasteId = ostomyPasteId,
                Count = 1
            };
            return View(shoppingCartOstomyPaste);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult OstomyPasteDetails(ShoppingCartOstomyPaste shoppingCartOstomyPaste)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartOstomyPaste.ApplicationUserId = claim.Value;

            ShoppingCartOstomyPaste cartFromDb = _shoppingCartOstomyPasteServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.OstomyPasteId == shoppingCartOstomyPaste.OstomyPasteId);

            if(cartFromDb == null)
            {
                _shoppingCartOstomyPasteServices.Add(shoppingCartOstomyPaste);

            }
            else
            {
                _shoppingCartOstomyPasteServices.IncrementCount(cartFromDb, shoppingCartOstomyPaste.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

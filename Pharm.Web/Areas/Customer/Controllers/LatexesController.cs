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
    public class LatexesController : Controller
    {
        private readonly ILatexServices _latexServices;
        private readonly IShoppingCartLatexServices _shoppingCartLatexServices;

        public LatexesController(ILatexServices latexServices, IShoppingCartLatexServices shoppingCartLatexServices)
        {
            _latexServices = latexServices;
            _shoppingCartLatexServices = shoppingCartLatexServices;
        }
        public IActionResult Index(int? page)
        {
            var latexs = _latexServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(latexs);
        }

        [HttpGet]
        public IActionResult LatexDetails(int latexId)
        {
            ShoppingCartLatex shoppingCartLatex = new ShoppingCartLatex
            {
                Latex = _latexServices.GetFirstOrDefault(x => x.Id == latexId),
                LatexId = latexId,
                Count = 1
            };
            return View(shoppingCartLatex);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult LatexDetails(ShoppingCartLatex shoppingCartLatex)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartLatex.ApplicationUserId = claim.Value;

            ShoppingCartLatex cartFromDb = _shoppingCartLatexServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value && x.LatexId == shoppingCartLatex.LatexId);

            if(cartFromDb == null)
            {
                _shoppingCartLatexServices.Add(shoppingCartLatex);

            }
            else
            {
                _shoppingCartLatexServices.IncrementCount(cartFromDb, shoppingCartLatex.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

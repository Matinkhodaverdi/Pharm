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
    public class ECGPapersController : Controller
    {
        private readonly IECGPaperServices _eCGPaperServices;
        private readonly IShoppingCartECGPaperServices _shoppingCartECGPaperServices;

        public ECGPapersController(IECGPaperServices eCGPaperServices, IShoppingCartECGPaperServices shoppingCartECGPaperServices)
        {
            _eCGPaperServices = eCGPaperServices;
            _shoppingCartECGPaperServices = shoppingCartECGPaperServices;
        }
        public IActionResult Index(int? page)
        {
            var eCGPapers = _eCGPaperServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(eCGPapers);
        }

        [HttpGet]
        public IActionResult ECGPaperDetails(int eCGPaperId)
        {
            ShoppingCartECGPaper shoppingCartECGPaper = new ShoppingCartECGPaper
            {
                ECGPaper = _eCGPaperServices.GetFirstOrDefault(x => x.Id == eCGPaperId),
                ECGPaperId = eCGPaperId,
                Count = 1
            };
            return View(shoppingCartECGPaper);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult ECGPaperDetails(ShoppingCartECGPaper shoppingCartECGPaper)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartECGPaper.ApplicationUserId = claim.Value;

            ShoppingCartECGPaper cartFromDb = _shoppingCartECGPaperServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.ECGPaperId == shoppingCartECGPaper.ECGPaperId);

            if(cartFromDb == null)
            {
                _shoppingCartECGPaperServices.Add(shoppingCartECGPaper);

            }
            else
            {
                _shoppingCartECGPaperServices.IncrementCount(cartFromDb, shoppingCartECGPaper.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

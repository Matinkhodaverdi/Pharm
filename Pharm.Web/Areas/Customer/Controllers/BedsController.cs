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
    public class BedsController : Controller
    {
        private readonly IBedServices _bedServices;
        private readonly IShoppingCartBedServices _shoppingCartBedServices;

        public BedsController(IBedServices bedServices, IShoppingCartBedServices shoppingCartBedServices)
        {
            _bedServices = bedServices;
            _shoppingCartBedServices = shoppingCartBedServices;
        }
        public IActionResult Index(int? page)
        {
            var beds = _bedServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(beds);
        }

        [HttpGet]
        public IActionResult BedDetails(int bedId)
        {
            ShoppingCartBed shoppingCartBed = new ShoppingCartBed
            {
                Bed = _bedServices.GetFirstOrDefault(x => x.Id == bedId),
                BedId = bedId,
                Count = 1
            };
            return View(shoppingCartBed);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult BedDetails(ShoppingCartBed shoppingCartBed)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartBed.ApplicationUserId = claim.Value;

            ShoppingCartBed cartFromDb = _shoppingCartBedServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.BedId == shoppingCartBed.BedId);

            if(cartFromDb == null)
            {
                _shoppingCartBedServices.Add(shoppingCartBed);

            }
            else
            {
                _shoppingCartBedServices.IncrementCount(cartFromDb, shoppingCartBed.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

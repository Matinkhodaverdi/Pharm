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
    public class SutureThreadsController : Controller
    {
        private readonly ISutureThreadServices _sutureThreadServices;
        private readonly IShoppingCartSutureThreadServices _shoppingCartSutureThreadServices;

        public SutureThreadsController(ISutureThreadServices sutureThreadServices, IShoppingCartSutureThreadServices shoppingCartSutureThreadServices)
        {
            _sutureThreadServices = sutureThreadServices;
            _shoppingCartSutureThreadServices = shoppingCartSutureThreadServices;
        }
        public IActionResult Index(int? page)
        {
            var sutureThreads = _sutureThreadServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(sutureThreads);
        }

        [HttpGet]
        public IActionResult SutureThreadDetails(int sutureThreadId)
        {
            ShoppingCartSutureThread shoppingCartSutureThread = new ShoppingCartSutureThread
            {
                SutureThread = _sutureThreadServices.GetFirstOrDefault(x => x.Id == sutureThreadId),
                SutureThreadId = sutureThreadId,
                Count = 1
            };
            return View(shoppingCartSutureThread);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult SutureThreadDetails(ShoppingCartSutureThread shoppingCartSutureThread)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartSutureThread.ApplicationUserId = claim.Value;

            ShoppingCartSutureThread cartFromDb = _shoppingCartSutureThreadServices.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.SutureThreadId == shoppingCartSutureThread.SutureThreadId);

            if(cartFromDb == null)
            {
                _shoppingCartSutureThreadServices.Add(shoppingCartSutureThread);

            }
            else
            {
                _shoppingCartSutureThreadServices.IncrementCount(cartFromDb, shoppingCartSutureThread.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

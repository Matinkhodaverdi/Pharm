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
    public class OxygenGeneratorsController : Controller
    {
        private readonly IShoppingCartOxygenGeneratorServices _shoppingCartOxygenGenerator;
        private readonly IOxygenGeneratorServices _oxygenGeneratorServices;

        public OxygenGeneratorsController(IShoppingCartOxygenGeneratorServices shoppingCartOxygenGenerator, IOxygenGeneratorServices oxygenGeneratorServices)
        {
            _shoppingCartOxygenGenerator = shoppingCartOxygenGenerator;
            _oxygenGeneratorServices = oxygenGeneratorServices;
        }
        public IActionResult Index(int? page)
        {
            var oxygenGenerators = _oxygenGeneratorServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(oxygenGenerators);
        }

        [HttpGet]
        public IActionResult OxygenGeneratorDetails(int OxygenGeneratorId)
        {
            ShoppingCartOxygenGenerator shoppingCartOxygenGenerator = new ShoppingCartOxygenGenerator
            {
                OxygenGenerator = _oxygenGeneratorServices.GetFirstOrDefault(x => x.Id == OxygenGeneratorId),
                OxygenGeneratorId = OxygenGeneratorId,
                Count = 1
            };
            return View(shoppingCartOxygenGenerator);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult OxygenGeneratorDetails(ShoppingCartOxygenGenerator shoppingCartOxygenGenerator)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            shoppingCartOxygenGenerator.ApplicationUserId = claim.Value;

            ShoppingCartOxygenGenerator cartFromDb = _shoppingCartOxygenGenerator.GetFirstOrDefault(x => x.ApplicationUserId == claim.Value &&
            x.OxygenGeneratorId == shoppingCartOxygenGenerator.OxygenGeneratorId);

            if(cartFromDb == null)
            {
                _shoppingCartOxygenGenerator.Add(shoppingCartOxygenGenerator);

            }
            else
            {
                _shoppingCartOxygenGenerator.IncrementCount(cartFromDb, shoppingCartOxygenGenerator.Count);

            }

            return RedirectToAction("Index");
        }
    }
}

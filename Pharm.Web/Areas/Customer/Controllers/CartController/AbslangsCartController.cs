using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.ViewModels.ShoppingCartVM;

namespace Pharm.Web.Areas.Customer.Controllers.CartController
{
    [Area("Customer")]
    public class AbslangsCartController : Controller
    {
        private readonly IShoppingCartAbslangServices _shoppingCartAbslang;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AbslangsCartController(IShoppingCartAbslangServices shoppingCartAbslang,
            SignInManager<IdentityUser> signInManager)
        {
            _shoppingCartAbslang = shoppingCartAbslang;
            _signInManager = signInManager;
        }

        public int OrderTotal { get; set; }


        public IActionResult Index()
        {
            var user = _signInManager.UserManager.FindByNameAsync(User.Identity.Name).Result;

            ShoppingCartAbslangVM shoppingCartAbslangVM = new ShoppingCartAbslangVM()
            {
                ListCart = _shoppingCartAbslang.GetAll(user.Id)
            };
            foreach (var cart in shoppingCartAbslangVM.ListCart)
            {
                cart.Price = GetPriceBasedOnQuantity(cart.Count, cart.Abslang.Price);
                shoppingCartAbslangVM.CartTotal += (cart.Price * cart.Count);
            }
            return View(shoppingCartAbslangVM);
        }


        private double GetPriceBasedOnQuantity(double quantity, double price)
        {

            return price;

        }
    }
}

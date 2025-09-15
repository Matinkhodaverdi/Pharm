using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models;
using Pharm.Models.Models.ShoppingCart;
using System.Diagnostics;
using System.Security.Claims;

namespace Pharm.Web.Areas.Customer.Controllers
{
    [Area("Admin")]
    public class AdminHomeController : Controller
    {
        
        public IActionResult Index()
        {
            
            return View();
        }

    }
}

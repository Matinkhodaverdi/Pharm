using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using Pharm.Models.ViewModels.AccountViewModels;
using System.Security.Claims;

namespace Pharm.Web.Areas.Identity.Controllers
{
//    [Area("Identity")]
//    public class AccountController : Controller
//    {
//        private readonly SignInManager<Users> signInManager;
//        private readonly UserManager<Users> userManager;
//        public AccountController(SignInManager<Users> signInManager, UserManager<Users> userManager)
//        {
//            this.signInManager = signInManager;
//            this.userManager = userManager;

//        }

//        public IActionResult Login()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Login(LoginViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.ReMemberMe, false);
//                if (result.Succeeded)
//                {
//                    return RedirectToAction("Index", "Home", new { area = "Customer" });
//                }
//                else
//                {
//                    ModelState.AddModelError("", "ایمیل یا رمز عبور اشتباه است");
//                    return View(model);
//                }

//            }
//            return View(model);
//        }


//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Register(RegisterViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                Users users = new Users()
//                {
//                    FullName = model.Name,
//                    Email = model.Email,
//                    UserName = model.Email,
//                };

//                var result = await userManager.CreateAsync(users, model.Password);

//                if (result.Succeeded)
//                {
//                    return RedirectToAction("Login", "Account", new { area = "Identity" });
//                }
//                else
//                {
//                    foreach (var error in result.Errors)
//                    {
//                        ModelState.AddModelError("", error.Description);
//                    }
//                    return View(model);
//                }

//            }
//            return View(model);
//        }


//        public IActionResult VerifyEmail()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> VerifyEmail(VerifyViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var user = await userManager.FindByNameAsync(model.Email);
//                if (user == null)
//                {
//                    ModelState.AddModelError("", "چیزی اشتباه است");
//                    return View(model);
//                }
//                else
//                {
//                    return RedirectToAction("ChangePassword", "Account", new { username = user.UserName });
//                }
//            }
//            return View(model);
//        }


//        public IActionResult ChangePassword(string username)
//        {
//            if (string.IsNullOrEmpty(username))
//            {
//                return RedirectToAction("VerifyEmail", "Account", new { area = "Identity" });

//            }
//            return View(new ChangePasswordViewModel { Email = username });
//        }

//        [HttpPost]
//        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                var user = await userManager.FindByNameAsync(model.Email);
//                if (user != null)
//                {
//                    var result = await userManager.RemovePasswordAsync(user);
//                    if (result.Succeeded)
//                    {
//                        result = await userManager.AddPasswordAsync(user, model.NewPassword);
//                        return RedirectToAction("Login", "Account");
//                    }
//                    else
//                    {
//                        foreach (var error in result.Errors)
//                        {
//                            ModelState.AddModelError("", error.Description);
//                        }
//                        return View(model);
//                    }
//                }
//                else
//                {
//                    ModelState.AddModelError("", "ایمیل پیدا نشد");
//                    return View(model);
//                }
//            }

//            else
//            {
//                ModelState.AddModelError("", "چیزی اشتباه است لطفا دوباره امتحان کنید!");
//                return View(model);
//            }
//        }

//        public async Task<IActionResult> Logout()
//        {
//            await signInManager.SignOutAsync();
//            return RedirectToAction("Index", "Home", new { area = "Customer" });
//        }
//    }
}
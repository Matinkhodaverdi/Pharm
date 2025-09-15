using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Enum;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HandSanitizerController : Controller
    {


        private readonly IHandSanitizerServices _handSanitizerServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ITypeCategoryServices _typeCategory;

        public HandSanitizerController(IHandSanitizerServices handSanitizerServices, ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment, ITypeCategoryServices typeCategory)
        {


            _handSanitizerServices = handSanitizerServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _typeCategory = typeCategory;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<HandSanitizer> handSanitizerList = _handSanitizerServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(handSanitizerList);
        }



        public IActionResult Upsert(int? id)
        {
            HandSanitizerVM handSanitizerVM = new()
            {
                HandSanitizer = new(),

                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                TypeList = _typeCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {

                return View(handSanitizerVM);
            }
            else
            {
                handSanitizerVM.HandSanitizer = _handSanitizerServices.GetFirstOrDefault(b => b.Id == id);

                return View(handSanitizerVM);

            }
            return View(handSanitizerVM);
        }

        [HttpPost]
        public IActionResult Upsert(HandSanitizerVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\handSanitizer");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.HandSanitizer.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.HandSanitizer.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.HandSanitizer.Image = fileName + extention;



                }
                if (obj.HandSanitizer.Id == 0)
                {
                    _handSanitizerServices.Add(obj);
                    TempData["Success"] = "ضدعفونی کننده با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _handSanitizerServices.Update(obj.HandSanitizer);
                TempData["Success"] = "ضدعفونی کننده با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _handSanitizerServices.GetFirstOrDefault(x => x.Id == id);
            _handSanitizerServices.Remove(obj);
            TempData["Success"] = "ضدعفونی کننده با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


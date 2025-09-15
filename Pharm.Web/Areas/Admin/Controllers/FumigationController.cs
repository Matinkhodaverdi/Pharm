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
    public class FumigationController : Controller
    {

    
        private readonly IFumigationServices _fumigationServices;
        private readonly IFumigationCategoryServices _fumigationCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEnumServices _enumServices;

        public FumigationController(IFumigationServices fumigationServices, IFumigationCategoryServices fumigationCategory,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment,IEnumServices enumServices)
        {

       
            _fumigationServices = fumigationServices;
            _fumigationCategory = fumigationCategory;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _enumServices = enumServices;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Fumigation> FumigationList = _fumigationServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(FumigationList);
        }



        public IActionResult Upsert(int? id)
        {
            FumigationVM fumigationVM = new()
            {
                Fumigation = new(),
                FumigationCategoryList = _fumigationCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
                ViewBag.timer = _enumServices.GetEnumList<TimerEnum>();
                return View(fumigationVM);
            }
            else
            {
                fumigationVM.Fumigation = _fumigationServices.GetFirstOrDefault(b => b.Id == id);
                ViewBag.timer = _enumServices.GetEnumList<TimerEnum>();
                return View(fumigationVM);

            }
            return View(fumigationVM);
        }

        [HttpPost]
        public IActionResult Upsert(FumigationVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\fumigation");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Fumigation.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Fumigation.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Fumigation.Image = fileName + extention;



                }
                if (obj.Fumigation.Id == 0)
                {
                    _fumigationServices.Add(obj);
                    TempData["Success"] = "دستگاه بخور با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _fumigationServices.Update(obj.Fumigation);
                TempData["Success"] = "دستگاه بخور با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _fumigationServices.GetFirstOrDefault(x => x.Id == id);
            _fumigationServices.Remove(obj);
            TempData["Success"] = "دستگاه بخور با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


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
    public class NitrileController : Controller
    {

    
        private readonly ILatexCategoryServices _latexCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly INitrileServices _nitrileServices;
        private readonly ISizeCategoryServices _sizeCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public NitrileController(ILatexCategoryServices latexCategory,ICountryCategoryServices countryCategory, INitrileServices nitrileServices,ISizeCategoryServices sizeCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _latexCategory = latexCategory;
            _countryCategory = countryCategory;
            _nitrileServices = nitrileServices;
            _sizeCategory = sizeCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Nitrile> nitrileList = _nitrileServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(nitrileList);
        }



        public IActionResult Upsert(int? id)
        {
            NitrileVM nitrileVM = new()
            {
                Nitrile = new(),
                LatexCategoryList = _latexCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                SizeList = _sizeCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
               
                return View(nitrileVM);
            }
            else
            {
                nitrileVM.Nitrile = _nitrileServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(nitrileVM);

            }
            return View(nitrileVM);
        }

        [HttpPost]
        public IActionResult Upsert(NitrileVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\nitrile");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Nitrile.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Nitrile.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Nitrile.Image = fileName + extention;



                }
                if (obj.Nitrile.Id == 0)
                {
                    _nitrileServices.Add(obj);
                    TempData["Success"] = "دستکش نیتریل با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _nitrileServices.Update(obj.Nitrile);
                TempData["Success"] = "دستکش نیتریل با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _nitrileServices.GetFirstOrDefault(x => x.Id == id);
            _nitrileServices.Remove(obj);
            TempData["Success"] = "دستکش نیتریل با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


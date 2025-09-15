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
    public class LatexController : Controller
    {

    
        private readonly ILatexCategoryServices _latexCategory;
        private readonly ILatexServices _latexServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly ISizeCategoryServices _sizeCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public LatexController(ILatexCategoryServices latexCategory, ILatexServices latexServices,ICountryCategoryServices countryCategory,ISizeCategoryServices sizeCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _latexCategory = latexCategory;
            _latexServices = latexServices;
            _countryCategory = countryCategory;
            _sizeCategory = sizeCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Latex> latexList = _latexServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(latexList);
        }



        public IActionResult Upsert(int? id)
        {
            LatexVM LatexVM = new()
            {
                Latex = new(),
                LatexCategoryList = _latexCategory.GetAll().Select(x => new SelectListItem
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
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
               
                return View(LatexVM);
            }
            else
            {
                LatexVM.Latex = _latexServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(LatexVM);

            }
            return View(LatexVM);
        }

        [HttpPost]
        public IActionResult Upsert(LatexVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\latex");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Latex.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Latex.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Latex.Image = fileName + extention;



                }
                if (obj.Latex.Id == 0)
                {
                    _latexServices.Add(obj);
                    TempData["Success"] = "دستکش لاتکس با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _latexServices.Update(obj.Latex);
                TempData["Success"] = "دستکش لاتکس با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _latexServices.GetFirstOrDefault(x => x.Id == id);
            _latexServices.Remove(obj);
            TempData["Success"] = "دستکش لاتکس با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


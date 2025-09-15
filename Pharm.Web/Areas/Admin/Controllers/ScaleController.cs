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
    public class ScaleController : Controller
    {

        private readonly IScaleCategoryServices _scaleCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IScaleServices _scaleServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEnumServices _enumServices;

        public ScaleController(IScaleCategoryServices scaleCategory,ICountryCategoryServices countryCategory, IScaleServices scaleServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment,IEnumServices enumServices)
        {

            _scaleCategory = scaleCategory;
            _countryCategory = countryCategory;
            _scaleServices = scaleServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _enumServices = enumServices;
        }
        public IActionResult Index(int? page)
        {
           
            IEnumerable<Scale> scaleList = _scaleServices.GetAll().ToPagedList(page ?? 1, 10);

            return View(scaleList);
        }



        public IActionResult Upsert(int? id)
        {
            ScaleVM scaleVM = new()
            {
                Scale = new(),
                CategoryScaleList = _scaleCategory.GetAll().Select(x => new SelectListItem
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
                })
            };

            if (id == null || id == 0)
            {
                ViewBag.gender = _enumServices.GetEnumList<GenderEnum>();
                return View(scaleVM);
            }
            else
            {
                scaleVM.Scale = _scaleServices.GetFirstOrDefault(b => b.Id == id);
                ViewBag.gender = _enumServices.GetEnumList<GenderEnum>();
                return View(scaleVM);

            }
            return View(scaleVM);
        }

        [HttpPost]
        public IActionResult Upsert(ScaleVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\scale");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Scale.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Scale.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Scale.Image = fileName + extention;



                }
                if (obj.Scale.Id == 0)
                {
                    _scaleServices.Add(obj);
                    TempData["Success"] = "ترازو با موفقیت ایجاد شد";
                
                    return RedirectToAction("Index");
                }
                else _scaleServices.Update(obj.Scale);
                TempData["Success"] = "ترازو با موفقیت ویرایش شد";
               
                return RedirectToAction("Index");
            }
           
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _scaleServices.GetFirstOrDefault(x => x.Id == id);
            _scaleServices.Remove(obj);
            TempData["Success"] = "ترازو با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


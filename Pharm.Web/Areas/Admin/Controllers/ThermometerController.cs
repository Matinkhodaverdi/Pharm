using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThermometerController : Controller
    {

        private readonly IThermometerServices _thermometerServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IThermometerCategoryServices _thermometerCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ThermometerController(IThermometerServices thermometerServices,ICountryCategoryServices countryCategory, IThermometerCategoryServices thermometerCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

            _thermometerServices = thermometerServices;
            _countryCategory = countryCategory;
            _thermometerCategory = thermometerCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Thermometer> thermometerList = _thermometerServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(thermometerList);
        }



        public IActionResult Upsert(int? id)
        {
            ThermometerVM thermometerVM = new()
            {
                Thermometer = new(),
                ThermometerCategoryList = _thermometerCategory.GetAll().Select(x => new SelectListItem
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
                return View(thermometerVM);
            }
            else
            {
                thermometerVM.Thermometer = _thermometerServices.GetFirstOrDefault(b => b.Id == id);
                return View(thermometerVM);

            }
            return View(thermometerVM);
        }

        [HttpPost]
        public IActionResult Upsert(ThermometerVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\thermometer");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Thermometer.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Thermometer.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Thermometer.Image = fileName + extention;



                }
                if (obj.Thermometer.Id == 0)
                {
                    _thermometerServices.Add(obj);
                    TempData["Success"] = "تب سنج با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _thermometerServices.Update(obj.Thermometer);
                TempData["Success"] = "تب سنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _thermometerServices.GetFirstOrDefault(x => x.Id == id);
            _thermometerServices.Remove(obj);
            TempData["Success"] = "تب سنج با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


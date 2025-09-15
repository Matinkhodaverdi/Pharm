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
    public class PressureController : Controller
    {


        private readonly IPressureServices _pressureServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IPressureCategoryServices _pressureCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public PressureController(IPressureServices pressureServices,ICountryCategoryServices countryCategory, IPressureCategoryServices pressureCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _pressureServices = pressureServices;
            _countryCategory = countryCategory;
            _pressureCategory = pressureCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Pressure> pressureList = _pressureServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(pressureList);
        }



        public IActionResult Upsert(int? id)
        {
            PressureVM PressureVM = new()
            {
                Pressure = new(),
                PressureCategoryList = _pressureCategory.GetAll().Select(x => new SelectListItem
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
                return View(PressureVM);
            }
            else
            {
                PressureVM.Pressure = _pressureServices.GetFirstOrDefault(b => b.Id == id);
                return View(PressureVM);

            }
            return View(PressureVM);
        }

        [HttpPost]
        public IActionResult Upsert(PressureVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\pressure");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Pressure.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Pressure.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Pressure.Image = fileName + extention;



                }
                if (obj.Pressure.Id == 0)
                {
                    _pressureServices.Add(obj);
                    TempData["Success"] = "فشارسنج با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _pressureServices.Update(obj.Pressure);
                TempData["Success"] = "فشارسنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _pressureServices.GetFirstOrDefault(x => x.Id == id);
            _pressureServices.Remove(obj);
            TempData["Success"] = "فشارسنج با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


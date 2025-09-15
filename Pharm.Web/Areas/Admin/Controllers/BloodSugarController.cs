using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BloodSugarController : Controller
    {

        private readonly IBloodSugarServices _bloodSugarServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBloodSugarCategoryServices _bloodSugarCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public BloodSugarController(IBloodSugarServices bloodSugarServices,ICountryCategoryServices countryCategory, IBloodSugarCategoryServices bloodSugarCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

            _bloodSugarServices = bloodSugarServices;
            _countryCategory = countryCategory;
            _bloodSugarCategory = bloodSugarCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<BloodSugar> BloodSugarList = _bloodSugarServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(BloodSugarList);
        }



        public IActionResult Upsert(int? id)
        {
            BloodSugarVM bloodSugarVM = new()
            {
                BloodSugar = new(),
                BloodSugarCategoryList = _bloodSugarCategory.GetAll().Select(x => new SelectListItem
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
                })
            };

            if (id == null || id == 0)
            {
                return View(bloodSugarVM);
            }
            else
            {
                bloodSugarVM.BloodSugar = _bloodSugarServices.GetFirstOrDefault(b => b.Id == id);
                return View(bloodSugarVM);

            }
            return View(bloodSugarVM);
        }

        [HttpPost]
        public IActionResult Upsert(BloodSugarVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\bloodSuger");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.BloodSugar.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.BloodSugar.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.BloodSugar.Image = fileName + extention;



                }
                if (obj.BloodSugar.Id == 0)
                {
                    _bloodSugarServices.Add(obj);
                    TempData["Success"] = "قند سنج با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _bloodSugarServices.Update(obj.BloodSugar);
                TempData["Success"] = "قند سنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _bloodSugarServices.GetFirstOrDefault(x => x.Id == id);
            _bloodSugarServices.Remove(obj);
            TempData["Success"] = "قند سنج با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


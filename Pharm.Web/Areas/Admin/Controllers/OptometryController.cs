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
    public class OptometryController : Controller
    {

        private readonly IOptometryCategoryServices _optometryCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IOptometryServices _optometryServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public OptometryController(IOptometryCategoryServices optometryCategory,ICountryCategoryServices countryCategory, IOptometryServices optometryServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

            _optometryCategory = optometryCategory;
            _countryCategory = countryCategory;
            _optometryServices = optometryServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Optometry> OptometryList = _optometryServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(OptometryList);
        }



        public IActionResult Upsert(int? id)
        {
            OptometryVM optometryVM = new()
            {
                Optometry = new(),
                OptometryCategoryList = _optometryCategory.GetAll().Select(x => new SelectListItem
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
                return View(optometryVM);
            }
            else
            {
                optometryVM.Optometry = _optometryServices.GetFirstOrDefault(b => b.Id == id);
                return View(optometryVM);

            }
            return View(optometryVM);
        }

        [HttpPost]
        public IActionResult Upsert(OptometryVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\optometry");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Optometry.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Optometry.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Optometry.Image = fileName + extention;



                }
                if (obj.Optometry.Id == 0)
                {
                    _optometryServices.Add(obj);
                    TempData["Success"] = "بینایی سنجی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _optometryServices.Update(obj.Optometry);
                TempData["Success"] = "بینایی سنجی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _optometryServices.GetFirstOrDefault(x => x.Id == id);
            _optometryServices.Remove(obj);
            TempData["Success"] = "بینایی سنجی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

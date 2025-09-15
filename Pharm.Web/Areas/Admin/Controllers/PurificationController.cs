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
    public class PurificationController : Controller
    {

        private readonly IPurificationCategoryServices _purificationCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IPurificationServices _purificationServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEnumServices _enumServices;

        public PurificationController(IPurificationCategoryServices purificationCategory, ICountryCategoryServices countryCategory, IPurificationServices purificationServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment, IEnumServices enumServices)
        {

            _purificationCategory = purificationCategory;
            _countryCategory = countryCategory;
            _purificationServices = purificationServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _enumServices = enumServices;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Purification> purificationList = _purificationServices.GetAll().ToPagedList(page ?? 1, 10);

            return View(purificationList);
        }



        public IActionResult Upsert(int? id)
        {
            PurificationVM purificationVM = new()
            {
                Purification = new(),
                PurificationCategoryList = _purificationCategory.GetAll().Select(x => new SelectListItem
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
                return View(purificationVM);
            }
            else
            {
                purificationVM.Purification = _purificationServices.GetFirstOrDefault(b => b.Id == id);
                ViewBag.gender = _enumServices.GetEnumList<GenderEnum>();
                return View(purificationVM);

            }
            return View(purificationVM);
        }

        [HttpPost]
        public IActionResult Upsert(PurificationVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\purification");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Purification.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Purification.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Purification.Image = fileName + extention;



                }
                if (obj.Purification.Id == 0)
                {
                    _purificationServices.Add(obj);
                    TempData["Success"] = " تصفیه هوا با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _purificationServices.Update(obj.Purification);
                TempData["Success"] = " تصفیه هوا با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _purificationServices.GetFirstOrDefault(x => x.Id == id);
            _purificationServices.Remove(obj);
            TempData["Success"] = " تصفیه هوا با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


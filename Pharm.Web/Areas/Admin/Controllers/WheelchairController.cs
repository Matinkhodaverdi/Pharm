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
    public class WheelchairController : Controller
    {

        private readonly IWheelchairCategoryServices _categoryWheelchair;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IWheelchairServices _wheelchairServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public WheelchairController(IWheelchairCategoryServices categoryWheelchair,ICountryCategoryServices countryCategory, IWheelchairServices wheelchairServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

            _categoryWheelchair = categoryWheelchair;
            _countryCategory = countryCategory;
            _wheelchairServices = wheelchairServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Wheelchair> WheelchairList = _wheelchairServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(WheelchairList);
        }



        public IActionResult Upsert(int? id)
        {
            WheelchairVM wheelchairVM = new()
            {
                Wheelchair = new(),
                CategoryWheelchairList = _categoryWheelchair.GetAll().Select(x => new SelectListItem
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
                return View(wheelchairVM);
            }
            else
            {
                wheelchairVM.Wheelchair = _wheelchairServices.GetFirstOrDefault(b => b.Id == id);
                return View(wheelchairVM);

            }
            return View(wheelchairVM);
        }

        [HttpPost]
        public IActionResult Upsert(WheelchairVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\wheelChair");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Wheelchair.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Wheelchair.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Wheelchair.Image = fileName + extention;



                }
                if (obj.Wheelchair.Id == 0)
                {
                    _wheelchairServices.Add(obj);
                    TempData["Success"] = "ویلچر با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _wheelchairServices.Update(obj.Wheelchair);
                TempData["Success"] = "ویلچر با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _wheelchairServices.GetFirstOrDefault(x => x.Id == id);
            _wheelchairServices.Remove(obj);
            TempData["Success"] = "ویلچر با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


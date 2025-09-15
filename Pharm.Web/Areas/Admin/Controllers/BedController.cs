using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Enum;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BedController : Controller
    {

    
        private readonly IBedServices _bedServices;
        private readonly IBedCategoryServices _bedCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public BedController(IBedServices bedServices, IBedCategoryServices bedCategory,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _bedServices = bedServices;
            _bedCategory = bedCategory;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Bed> BedList = _bedServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(BedList);
        }



        public IActionResult Upsert(int? id)
        {
            BedVM bedVM = new()
            {
                Bed = new(),
                BedCategoryList = _bedCategory.GetAll().Select(x => new SelectListItem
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
               
                return View(bedVM);
            }
            else
            {
                bedVM.Bed = _bedServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(bedVM);

            }
            return View(bedVM);
        }

        [HttpPost]
        public IActionResult Upsert(BedVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\bed");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Bed.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Bed.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Bed.Image = fileName + extention;



                }
                if (obj.Bed.Id == 0)
                {
                    _bedServices.Add(obj);
                    TempData["Success"] = "تخت بیمار با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _bedServices.Update(obj.Bed);
                TempData["Success"] = "تخت بیمار با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _bedServices.GetFirstOrDefault(x => x.Id == id);
            _bedServices.Remove(obj);
            TempData["Success"] = "تخت بیمار با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


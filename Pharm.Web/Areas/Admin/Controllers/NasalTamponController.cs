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
    public class NasalTamponController : Controller
    {

    
        private readonly INasalTamponServices _nasalTamponServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public NasalTamponController(INasalTamponServices nasalTamponServices,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _nasalTamponServices = nasalTamponServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<NasalTampon> nasalTamponList = _nasalTamponServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(nasalTamponList);
        }



        public IActionResult Upsert(int? id)
        {
            NasalTamponVM nasalTamponVM = new()
            {
                NasalTampon = new(),
               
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
               
                return View(nasalTamponVM);
            }
            else
            {
                nasalTamponVM.NasalTampon = _nasalTamponServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(nasalTamponVM);

            }
            return View(nasalTamponVM);
        }

        [HttpPost]
        public IActionResult Upsert(NasalTamponVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\nasalTampon");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.NasalTampon.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.NasalTampon.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.NasalTampon.Image = fileName + extention;



                }
                if (obj.NasalTampon.Id == 0)
                {
                    _nasalTamponServices.Add(obj);
                    TempData["Success"] = "تامپون بینی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _nasalTamponServices.Update(obj.NasalTampon);
                TempData["Success"] = "تامپون بینی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _nasalTamponServices.GetFirstOrDefault(x => x.Id == id);
            _nasalTamponServices.Remove(obj);
            TempData["Success"] = "تامپون بینی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


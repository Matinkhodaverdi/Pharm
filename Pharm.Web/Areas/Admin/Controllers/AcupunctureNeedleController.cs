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
    public class AcupunctureNeedleController : Controller
    {

    
        private readonly IAcupunctureNeedleServices _acupunctureNeedle;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public AcupunctureNeedleController(IAcupunctureNeedleServices acupunctureNeedle,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _acupunctureNeedle = acupunctureNeedle;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<AcupunctureNeedle> acupunctureNeedleList = _acupunctureNeedle.GetAll().ToPagedList(page ?? 1 , 10);
            return View(acupunctureNeedleList);
        }



        public IActionResult Upsert(int? id)
        {
            AcupunctureNeedleVM acupunctureNeedleVM = new()
            {
                AcupunctureNeedle = new(),
     
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryCategoryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
               
                return View(acupunctureNeedleVM);
            }
            else
            {
                acupunctureNeedleVM.AcupunctureNeedle = _acupunctureNeedle.GetFirstOrDefault(b => b.Id == id);
                
                return View(acupunctureNeedleVM);

            }
            return View(acupunctureNeedleVM);
        }

        [HttpPost]
        public IActionResult Upsert(AcupunctureNeedleVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\acupunctureNeedle");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.AcupunctureNeedle.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.AcupunctureNeedle.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.AcupunctureNeedle.Image = fileName + extention;



                }
                if (obj.AcupunctureNeedle.Id == 0)
                {
                    _acupunctureNeedle.Add(obj);
                    TempData["Success"] = "سوزن طب سنتی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _acupunctureNeedle.Update(obj.AcupunctureNeedle);
                TempData["Success"] = "سوزن طب سنتی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _acupunctureNeedle.GetFirstOrDefault(x => x.Id == id);
            _acupunctureNeedle.Remove(obj);
            TempData["Success"] = "سوزن طب سنتی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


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
    public class WashingSetController : Controller
    {

    
        private readonly INumberCategoryServices _numberCategory;
        private readonly IWashingSetServices _washingSetServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public WashingSetController(INumberCategoryServices numberCategory, IWashingSetServices washingSetServices,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _numberCategory = numberCategory;
            _washingSetServices = washingSetServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<WashingSet> washingSetList = _washingSetServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(washingSetList);
        }



        public IActionResult Upsert(int? id)
        {
            WashingSetVM washingSetVM = new()
            {
                WashingSet = new(),
                NumberCategoryList = _numberCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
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
               
                return View(washingSetVM);
            }
            else
            {
                washingSetVM.WashingSet = _washingSetServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(washingSetVM);

            }
            return View(washingSetVM);
        }

        [HttpPost]
        public IActionResult Upsert(WashingSetVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\washingSet");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.WashingSet.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.WashingSet.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.WashingSet.Image = fileName + extention;



                }
                if (obj.WashingSet.Id == 0)
                {
                    _washingSetServices.Add(obj);
                    TempData["Success"] = "پیپت شستشو با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _washingSetServices.Update(obj.WashingSet);
                TempData["Success"] = " پیپت شستشو با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _washingSetServices.GetFirstOrDefault(x => x.Id == id);
            _washingSetServices.Remove(obj);
            TempData["Success"] = "پیپت شستشو با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


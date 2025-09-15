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
    public class EpiduralNeedleController : Controller
    {

    
        private readonly IEpiduralNeedleServices _epiduralNeedleServices;
        private readonly IEpiduralNeedleSizeServices _epiduralNeedleSize;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public EpiduralNeedleController(IEpiduralNeedleServices epiduralNeedleServices, IEpiduralNeedleSizeServices epiduralNeedleSize,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _epiduralNeedleServices = epiduralNeedleServices;
            _epiduralNeedleSize = epiduralNeedleSize;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<EpiduralNeedle> epiduralNeedleList = _epiduralNeedleServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(epiduralNeedleList);
        }



        public IActionResult Upsert(int? id)
        {
            EpiduralNeedleVM epiduralNeedleVM = new()
            {
                EpiduralNeedle = new(),
                EpiduralNeedleSizeList = _epiduralNeedleSize.GetAll().Select(x => new SelectListItem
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
               
                return View(epiduralNeedleVM);
            }
            else
            {
                epiduralNeedleVM.EpiduralNeedle = _epiduralNeedleServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(epiduralNeedleVM);

            }
            return View(epiduralNeedleVM);
        }

        [HttpPost]
        public IActionResult Upsert(EpiduralNeedleVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\epiduralNeedle");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.EpiduralNeedle.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.EpiduralNeedle.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.EpiduralNeedle.Image = fileName + extention;



                }
                if (obj.EpiduralNeedle.Id == 0)
                {
                    _epiduralNeedleServices.Add(obj);
                    TempData["Success"] = "سوزن اپیدورال با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _epiduralNeedleServices.Update(obj.EpiduralNeedle);
                TempData["Success"] = "سوزن اپیدورال با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _epiduralNeedleServices.GetFirstOrDefault(x => x.Id == id);
            _epiduralNeedleServices.Remove(obj);
            TempData["Success"] = "سوزن اپیدورال با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


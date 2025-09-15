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
    public class OstomyPowderController : Controller
    {

    
        private readonly IOstomyPowderServices _ostomyPowderServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IOstomyPowderSizeServices _ostomyPowderSize;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public OstomyPowderController(IOstomyPowderServices ostomyPowderServices,ICountryCategoryServices countryCategory, IOstomyPowderSizeServices ostomyPowderSize, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _ostomyPowderServices = ostomyPowderServices;
            _countryCategory = countryCategory;
            _ostomyPowderSize = ostomyPowderSize;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<OstomyPowder> ostomyPowderList = _ostomyPowderServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPowderList);
        }



        public IActionResult Upsert(int? id)
        {
            OstomyPowderVM ostomyPowderVM = new()
            {
                OstomyPowder = new(),
                OstomyPowderSizeList = _ostomyPowderSize.GetAll().Select(x => new SelectListItem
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
               
                return View(ostomyPowderVM);
            }
            else
            {
                ostomyPowderVM.OstomyPowder = _ostomyPowderServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(ostomyPowderVM);

            }
            return View(ostomyPowderVM);
        }

        [HttpPost]
        public IActionResult Upsert(OstomyPowderVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\ostomyPowder");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.OstomyPowder.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.OstomyPowder.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.OstomyPowder.Image = fileName + extention;



                }
                if (obj.OstomyPowder.Id == 0)
                {
                    _ostomyPowderServices.Add(obj);
                    TempData["Success"] = "پودراستومی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _ostomyPowderServices.Update(obj.OstomyPowder);
                TempData["Success"] = "پودراستومی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _ostomyPowderServices.GetFirstOrDefault(x => x.Id == id);
            _ostomyPowderServices.Remove(obj);
            TempData["Success"] = "پودراستومی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


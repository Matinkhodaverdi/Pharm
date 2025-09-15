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
    public class SurgicalBraController : Controller
    {
        private readonly ISurgicalBraServices _surgicalBraServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly ISurgicalBraCategoryServices _surgicalBraCategory;
        private readonly IBrandServices _brandServices;
        private readonly IColorServices _colorServices;
        private readonly IAroundTheChestServices _aroundTheChest;
        private readonly ISizeCategoryServices _sizeCategory;
        private readonly IWebHostEnvironment _hostEnvironment;
      
        public SurgicalBraController(ISurgicalBraServices surgicalBraServices,ICountryCategoryServices countryCategory, ISurgicalBraCategoryServices surgicalBraCategory, IBrandServices brandServices,
            IColorServices colorServices,IAroundTheChestServices aroundTheChest,ISizeCategoryServices sizeCategory,
            IWebHostEnvironment hostEnvironment)
        {

            _surgicalBraServices = surgicalBraServices;
            _countryCategory = countryCategory;
            _surgicalBraCategory = surgicalBraCategory;
            _brandServices = brandServices;
            _colorServices = colorServices;
            _aroundTheChest = aroundTheChest;
            _sizeCategory = sizeCategory;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<SurgicalBra> surgicalBraList = _surgicalBraServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(surgicalBraList);
        }



        public IActionResult Upsert(int? id)
        {
            SurgicalBraVM SurgicalBraVM = new()
            {
                SurgicalBra = new(),
                SurgicalBraCategoryList = _surgicalBraCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                ColorList = _colorServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                SizeList = _sizeCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                AroundTheChestList = _aroundTheChest.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
               
                return View(SurgicalBraVM);
            }
            else
            {
                SurgicalBraVM.SurgicalBra = _surgicalBraServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(SurgicalBraVM);

            }
            return View(SurgicalBraVM);
        }

        [HttpPost]
        public IActionResult Upsert(SurgicalBraVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\surgicalBra");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.SurgicalBra.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.SurgicalBra.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.SurgicalBra.Image = fileName + extention;



                }
                if (obj.SurgicalBra.Id == 0)
                {
                    _surgicalBraServices.Add(obj);
                    TempData["Success"] = "سوتین بعداز جراحی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _surgicalBraServices.Update(obj.SurgicalBra);
                TempData["Success"] = "سوتین بعداز جراحی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _surgicalBraServices.GetFirstOrDefault(x => x.Id == id);
            _surgicalBraServices.Remove(obj);
            TempData["Success"] = "سوتین بعداز جراحی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


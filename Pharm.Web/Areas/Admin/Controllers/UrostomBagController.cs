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
    public class UrostomBagController : Controller
    {

    
        private readonly IUrostomBagServices _urostomBag;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IUrostomBagCategoryServices _urostomBagCategory;
        private readonly IUrostomBagSizeServices _urostomBagSize;
        private readonly IColorServices _colorServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public UrostomBagController(IUrostomBagServices urostomBag,ICountryCategoryServices countryCategory, IUrostomBagCategoryServices urostomBagCategory,
            IUrostomBagSizeServices urostomBagSize,IColorServices colorServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _urostomBag = urostomBag;
            _countryCategory = countryCategory;
            _urostomBagCategory = urostomBagCategory;
            _urostomBagSize = urostomBagSize;
            _colorServices = colorServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<UrostomBag> urostomBagList = _urostomBag.GetAll().ToPagedList(page ?? 1, 10);
            return View(urostomBagList);
        }



        public IActionResult Upsert(int? id)
        {
            UrostomBagVM urostomBagVM = new()
            {
                UrostomBag = new(),
                UrostomBagCategoryList = _urostomBagCategory.GetAll().Select(x => new SelectListItem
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
                }),
                UrostomBagSizeList = _urostomBagSize.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                ColorList = _colorServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
               
                return View(urostomBagVM);
            }
            else
            {
                urostomBagVM.UrostomBag = _urostomBag.GetFirstOrDefault(b => b.Id == id);
                
                return View(urostomBagVM);

            }
            return View(urostomBagVM);
        }

        [HttpPost]
        public IActionResult Upsert(UrostomBagVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\urostomBag");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.UrostomBag.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.UrostomBag.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.UrostomBag.Image = fileName + extention;



                }
                if (obj.UrostomBag.Id == 0)
                {
                    _urostomBag.Add(obj);
                    TempData["Success"] = "کیسه یورستومی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _urostomBag.Update(obj.UrostomBag);
                TempData["Success"] = "کیسه یورستومی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _urostomBag.GetFirstOrDefault(x => x.Id == id);
            _urostomBag.Remove(obj);
            TempData["Success"] = "کیسه یورستومی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


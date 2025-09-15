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
    public class OxygenGeneratorController : Controller
    {
        private readonly IOxygenGeneratorServices _oxygenGeneratorServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IOxygenGeneratorCategoryServices _oxygenGeneratorCategory;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IBrandServices _brandServices;

        public OxygenGeneratorController(IOxygenGeneratorServices oxygenGeneratorServices,ICountryCategoryServices countryCategory, IOxygenGeneratorCategoryServices oxygenGeneratorCategory,
            IWebHostEnvironment hostEnvironment, IBrandServices brandServices)
        {
            _oxygenGeneratorServices = oxygenGeneratorServices;
            _countryCategory = countryCategory;
            _oxygenGeneratorCategory = oxygenGeneratorCategory;
            _hostEnvironment = hostEnvironment;
            _brandServices = brandServices;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<OxygenGenerator> oxygenGeneratorList = _oxygenGeneratorServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(oxygenGeneratorList);
        }

        public IActionResult Upsert(int? id)
        {
            OxygenGeneratorVM oxygenGeneratorVM = new()
            {
                OxygenGenerator = new(),
                OxygenGeneratorList = _oxygenGeneratorCategory.GetAll().Select(x => new SelectListItem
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
            };
            if (id == null || id == 0)
            {
                //CREATE
                return View(oxygenGeneratorVM);
            }
            else
            {
                //UPDATE
                oxygenGeneratorVM.OxygenGenerator = _oxygenGeneratorServices.GetFirstOrDefault(x=> x.Id == id);
                return View(oxygenGeneratorVM);
            }
            return View(oxygenGeneratorVM);
        }

        [HttpPost]
        public IActionResult Upsert(OxygenGeneratorVM obj, IFormFile? file)
        {
            string wwwroot = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwroot, @"images/oxygenGenerator");
                    var extentions = Path.GetExtension(file.FileName);

                    if(obj.OxygenGenerator.Image != null)
                    {
                        var oldImageUrl = Path.Combine(wwwroot, obj.OxygenGenerator.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImageUrl))
                        {
                            System.IO.File.Delete(oldImageUrl);
                        }
                    }
                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extentions), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.OxygenGenerator.Image = fileName + extentions;

                }
                if (obj.OxygenGenerator.Id == 0)
                {
                    _oxygenGeneratorServices.Add(obj);
                    TempData["Success"] = "دستگاه اکسیژن ساز با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else
                {
                    _oxygenGeneratorServices.Update(obj.OxygenGenerator);
                    TempData["Success"] = "دستگاه اکسیژن ساز با موفقیت ویرایش شد";
                    return RedirectToAction("Index");
                }
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _oxygenGeneratorServices.GetFirstOrDefault(x => x.Id == id);
            _oxygenGeneratorServices.Remove(obj);
            TempData["Success"] = "دستگاه اکسیژن ساز با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

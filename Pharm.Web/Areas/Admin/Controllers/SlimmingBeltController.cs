using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlimmingBeltController : Controller
    {
        private readonly ISlimmingBeltCategoryServices _slimmingBeltCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly ISlimmingBeltServices _slimmingBeltServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public SlimmingBeltController(ISlimmingBeltCategoryServices slimmingBeltCategory,ICountryCategoryServices countryCategory,ISlimmingBeltServices slimmingBeltServices,
            IBrandServices brandServices,IWebHostEnvironment hostEnvironment)
        {
            _slimmingBeltCategory = slimmingBeltCategory;
            _countryCategory = countryCategory;
            _slimmingBeltServices = slimmingBeltServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<SlimmingBelt> slimmingBelts = _slimmingBeltServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(slimmingBelts);
        }

        public IActionResult Upsert(int? id)
        {
            SlimmingBeltVM slimmingBeltVM = new()
            {
                SlimmingBelt = new(),
                SlimmingBeltList = _slimmingBeltCategory.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }),
            };
            if(id == null || id == 0)
            {
                //CREATE
                return View(slimmingBeltVM);
            }
            else
            {
                slimmingBeltVM.SlimmingBelt = _slimmingBeltServices.GetFirstOrDefault(s => s.Id == id);
                return View(slimmingBeltVM);

            }

            return View(slimmingBeltVM);
        }

        [HttpPost]
        public IActionResult Upsert(SlimmingBeltVM obj,IFormFile? file)
        {
            var wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if(file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\slimmingBelt");
                    var extentions = Path.GetExtension(file.FileName);

                    if(obj.SlimmingBelt.Image != null)
                    {
                        var oldImagPath = Path.Combine(wwwRootPath,obj.SlimmingBelt.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagPath))
                        {
                            System.IO.File.Delete(oldImagPath);
                        }
                            
                    }
                    using (var fileStreams = new FileStream(Path.Combine(uploads, fileName + extentions),FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }

                    obj.SlimmingBelt.Image = fileName + extentions;

                    
                }
                if (obj.SlimmingBelt.Id == 0)
                {
                    _slimmingBeltServices.Add(obj);
                    TempData["Success"] = "کمربند لاغری با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _slimmingBeltServices.Update(obj.SlimmingBelt);
                TempData["Success"] = "کمربند لاغری با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }


        public IActionResult Delete(int? id)
        {
            var obj = _slimmingBeltServices.GetFirstOrDefault(x => x.Id == id);
            _slimmingBeltServices.Remove(obj);
            TempData["Success"] = "کمربند لاغری با موفقیت حذف شد";
            return RedirectToAction("Index");
        }

    }
}

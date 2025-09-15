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
    public class TrolleyController : Controller
    {

        private readonly ITrolleyCategoryServices _trolleyCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly ITrolleyServices _trolleyServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IModelCategoryServices _modelCategory;
        private readonly ISizeCategoryServices _sizeCategory;

        public TrolleyController(ITrolleyCategoryServices trolleyCategory,ICountryCategoryServices countryCategory, ITrolleyServices trolleyServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment,IModelCategoryServices modelCategory,ISizeCategoryServices sizeCategory)
        {


            _trolleyCategory = trolleyCategory;
            _countryCategory = countryCategory;
            _trolleyServices = trolleyServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _modelCategory = modelCategory;
            _sizeCategory = sizeCategory;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Trolley> trolleyList = _trolleyServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(trolleyList);
        }



        public IActionResult Upsert(int? id)
        {
            TrolleyVM TrolleyVM = new()
            {
                Trolley = new(),
                TrolleyCategoryList = _trolleyCategory.GetAll().Select(x => new SelectListItem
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
                ModelCategoryList = _modelCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                SizeCategoryList = _sizeCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
            };

            if (id == null || id == 0)
            {
                return View(TrolleyVM);
            }
            else
            {
                TrolleyVM.Trolley = _trolleyServices.GetFirstOrDefault(b => b.Id == id);
                return View(TrolleyVM);

            }
            return View(TrolleyVM);
        }

        [HttpPost]
        public IActionResult Upsert(TrolleyVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\trolleys");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Trolley.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Trolley.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Trolley.Image = fileName + extention;



                }
                if (obj.Trolley.Id == 0)
                {
                    _trolleyServices.Add(obj);
                    TempData["Success"] = "ترالی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _trolleyServices.Update(obj.Trolley);
                TempData["Success"] = "ترالی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _trolleyServices.GetFirstOrDefault(x => x.Id == id);
            _trolleyServices.Remove(obj);
            TempData["Success"] = "ترالی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


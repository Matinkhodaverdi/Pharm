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
    public class LiftController : Controller
    {

        private readonly ILiftCategoryServices _liftCategory;
        private readonly ILiftServices _liftServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEnumServices _enumServices;

        public LiftController(ILiftCategoryServices liftCategory, ILiftServices liftServices,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment,IEnumServices enumServices)
        {

            
            _liftCategory = liftCategory;
            _liftServices = liftServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _enumServices = enumServices;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Lift> liftList = _liftServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(liftList);
        }



        public IActionResult Upsert(int? id)
        {
            LiftVM liftVM = new()
            {
                Lift = new(),
                LiftCategoryList = _liftCategory.GetAll().Select(x => new SelectListItem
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
                ViewBag.control = _enumServices.GetEnumList<TimerEnum>();
                return View(liftVM);
            }
            else
            {
                liftVM.Lift = _liftServices.GetFirstOrDefault(b => b.Id == id);
                ViewBag.control = _enumServices.GetEnumList<TimerEnum>();
                return View(liftVM);

            }
            return View(liftVM);
        }

        [HttpPost]
        public IActionResult Upsert(LiftVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\lifts");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Lift.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Lift.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Lift.Image = fileName + extention;



                }
                if (obj.Lift.Id == 0)
                {
                    _liftServices.Add(obj);
                    TempData["Success"] = "بالابر با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _liftServices.Update(obj.Lift);
                TempData["Success"] = "بالابر با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _liftServices.GetFirstOrDefault(x => x.Id == id);
            _liftServices.Remove(obj);
            TempData["Success"] = "بالابر با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


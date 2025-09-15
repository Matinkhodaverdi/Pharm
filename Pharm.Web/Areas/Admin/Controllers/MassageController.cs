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
    public class MassageController : Controller
    {

        private readonly IMassageCategoryServices _massageCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IMassageServices _massageServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IEnumServices _enumServices;

        public MassageController(IMassageCategoryServices massageCategory,ICountryCategoryServices countryCategory, IMassageServices massageServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment,IEnumServices enumServices)
        {

            _massageCategory = massageCategory;
            _countryCategory = countryCategory;
            _massageServices = massageServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _enumServices = enumServices;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Massage> MassageList = _massageServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(MassageList);
        }



        public IActionResult Upsert(int? id)
        {
            MassageVM massageVM = new()
            {
                Massage = new(),
                MassageCategoryList = _massageCategory.GetAll().Select(x => new SelectListItem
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
                return View(massageVM);
            }
            else
            {
                massageVM.Massage = _massageServices.GetFirstOrDefault(b => b.Id == id);
                ViewBag.control = _enumServices.GetEnumList<TimerEnum>();
                return View(massageVM);

            }
            return View(massageVM);
        }

        [HttpPost]
        public IActionResult Upsert(MassageVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\massage");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Massage.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Massage.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Massage.Image = fileName + extention;



                }
                if (obj.Massage.Id == 0)
                {
                    _massageServices.Add(obj);
                    TempData["Success"] = "ماساژور با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _massageServices.Update(obj.Massage);
                TempData["Success"] = "ماساژور با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _massageServices.GetFirstOrDefault(x => x.Id == id);
            _massageServices.Remove(obj);
            TempData["Success"] = "ماساژور با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

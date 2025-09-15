using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Services;
using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TioletController : Controller
    {
        private readonly ITioletCategoryServices _tioletCategory;
        private readonly ITioletServices _tioletServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public TioletController(ITioletCategoryServices tioletCategory,ITioletServices  tioletServices,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {
            _tioletCategory = tioletCategory;
            _tioletServices = tioletServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<Tiolet> tioletList = _tioletServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(tioletList);
        }

        public IActionResult Upsert(int? id)
        {
            TioletVM tioletVM = new()
            {
                Tiolet = new(),
                TioletCategoryList = _tioletCategory.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                }),
            };

            //CREATE
            if (id == null || id == 0)
            {
                return View(tioletVM);
            }
            else
            {
                //UPDATE
                tioletVM.Tiolet = _tioletServices.GetFirstOrDefault(i => i.Id == id);
                return View(tioletVM);
            }
            return View(tioletVM);
        }

        [HttpPost]
        public IActionResult Upsert(TioletVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\tiolet");
                    var extentions = Path.GetExtension(file.FileName);

                    if (obj.Tiolet.Image != null)
                    {
                        var OldImageUrl = Path.Combine(wwwRootPath, obj.Tiolet.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(OldImageUrl))
                        {
                            System.IO.File.Delete(OldImageUrl);
                        }
                    }

                    using (var fileStreams = new FileStream(Path.Combine(uploads, fileName + extentions), FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }

                    obj.Tiolet.Image = fileName + extentions;
                }

                if (obj.Tiolet.Id == 0)
                {
                    _tioletServices.Add(obj);
                    TempData["Success"] = "توالت فرنگی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");

                }
                else _tioletServices.Update(obj.Tiolet);
                TempData["Success"] = "توالت فرنگی با موفقیت ویرایش شد";
                return RedirectToAction("Index");

            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _tioletServices.GetFirstOrDefault(i => i.Id == id);
            _tioletServices.Remove(obj);
            TempData["Success"] = "توالت فرنگی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

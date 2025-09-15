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
    public class SurfaceController : Controller
    {


        private readonly ISurfaceServices _surfaceServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ITypeCategoryServices _typeCategory;

        public SurfaceController(ISurfaceServices surfaceServices, ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment, ITypeCategoryServices typeCategory)
        {


            _surfaceServices = surfaceServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            _typeCategory = typeCategory;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<Surface> SurfaceList = _surfaceServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(SurfaceList);
        }



        public IActionResult Upsert(int? id)
        {
            SurfaceVM surfaceVM = new()
            {
                Surface = new(),

                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                TypeList = _typeCategory.GetAll().Select(x => new SelectListItem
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

                return View(surfaceVM);
            }
            else
            {
                surfaceVM.Surface = _surfaceServices.GetFirstOrDefault(b => b.Id == id);

                return View(surfaceVM);

            }
            return View(surfaceVM);
        }

        [HttpPost]
        public IActionResult Upsert(SurfaceVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\surface");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Surface.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Surface.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Surface.Image = fileName + extention;



                }
                if (obj.Surface.Id == 0)
                {
                    _surfaceServices.Add(obj);
                    TempData["Success"] = "ضدعفونی کننده با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _surfaceServices.Update(obj.Surface);
                TempData["Success"] = "ضدعفونی کننده با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _surfaceServices.GetFirstOrDefault(x => x.Id == id);
            _surfaceServices.Remove(obj);
            TempData["Success"] = "ضدعفونی کننده با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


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
    public class MicroneedlingPenController : Controller
    {
        private readonly IMicroneedlingPenServices _microneedlingPen;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;

        public MicroneedlingPenController(IMicroneedlingPenServices microneedlingPen,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {
            _microneedlingPen = microneedlingPen;
           _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<MicroneedlingPen> microneedlingPenList = _microneedlingPen.GetAll().ToPagedList(page ?? 1, 10);
            return View(microneedlingPenList);
        }


        public IActionResult Upsert(int id)
        {
            MicroneedlingPenVM microneedlingPenVM = new()
            {
                MicroneedlingPen = new(),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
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
            if (id == 0 || id == null)
            {
                return View(microneedlingPenVM);

            }
            else
            {
                microneedlingPenVM.MicroneedlingPen = _microneedlingPen.GetFirstOrDefault(x => x.Id == id);
                return View(microneedlingPenVM);
            }


            return View(microneedlingPenVM);
        }



        [HttpPost]
        public IActionResult Upsert(MicroneedlingPenVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    var fileName = Guid.NewGuid().ToString();
                    string uploads = Path.Combine(wwwRootPath, @"images\microneedlingPen");
                    var extentions = Path.GetExtension(file.FileName);

                    if (obj.MicroneedlingPen.Image != null)
                    {
                        var oldImgPath = Path.Combine(wwwRootPath, obj.MicroneedlingPen.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImgPath))
                        {
                            System.IO.File.Delete(oldImgPath);
                        }
                    }
                    using (var fileStreams = new FileStream(Path.Combine(uploads,fileName + extentions),FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }
                    obj.MicroneedlingPen.Image = fileName + extentions;
                }

                if (obj.MicroneedlingPen.Id == 0)
                {
                    _microneedlingPen.Add(obj);
                    TempData["Success"] = "قلم میکرونیدلینگ با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else
                
                    _microneedlingPen.Update(obj.MicroneedlingPen);
                    TempData["Success"] = "قلم میکرونیدلینگ با موفقیت ویرایش شد";
                    return RedirectToAction("Index");
               
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _microneedlingPen.GetFirstOrDefault(x => x.Id == id);
            _microneedlingPen.Remove(obj);
            TempData["Success"] = "قلم میکرونیدلینگ با موفقیت حذف شد";
            return RedirectToAction("Index");
        }

    }
}

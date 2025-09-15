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
    public class SutureThreadController : Controller
    {


        private readonly ISutureThreadServices _sutureThreadServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IColorServices _colorServices;
        private readonly IWebHostEnvironment _hostEnvironment;


        public SutureThreadController(ISutureThreadServices sutureThreadServices,ICountryCategoryServices countryCategory, IBrandServices brandServices, IColorServices colorServices
           ,IWebHostEnvironment hostEnvironment)
        {


            _sutureThreadServices = sutureThreadServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _colorServices = colorServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<SutureThread> SutureThreadList = _sutureThreadServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(SutureThreadList);
        }



        public IActionResult Upsert(int? id)
        {
            SutureThreadVM sutureThreadVM = new()
            {
                SutureThread = new(),
                ColorList = _colorServices.GetAll().Select(x => new SelectListItem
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

                return View(sutureThreadVM);
            }
            else
            {
                sutureThreadVM.SutureThread = _sutureThreadServices.GetFirstOrDefault(b => b.Id == id);

                return View(sutureThreadVM);

            }
            return View(sutureThreadVM);
        }

        [HttpPost]
        public IActionResult Upsert(SutureThreadVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\sutureThread");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.SutureThread.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.SutureThread.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.SutureThread.Image = fileName + extention;



                }
                if (obj.SutureThread.Id == 0)
                {
                    _sutureThreadServices.Add(obj);
                    TempData["Success"] = "نخ بخیه با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _sutureThreadServices.Update(obj.SutureThread);
                TempData["Success"] = "نخ بخیه با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _sutureThreadServices.GetFirstOrDefault(x => x.Id == id);
            _sutureThreadServices.Remove(obj);
            TempData["Success"] = "نخ بخیه با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


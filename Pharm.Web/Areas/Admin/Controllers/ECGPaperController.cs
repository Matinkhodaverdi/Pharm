using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ECGPaperController : Controller
    {


        private readonly IECGPaperServices _eCGPaperServices;
        private readonly IPaperChannelServices _paperChannelServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;


        public ECGPaperController(IECGPaperServices eCGPaperServices, IPaperChannelServices paperChannelServices, ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _eCGPaperServices = eCGPaperServices;
            _paperChannelServices = paperChannelServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;

        }

        public IActionResult Index(int? page)
        {
            IEnumerable<ECGPaper> ECGPaperList = _eCGPaperServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(ECGPaperList);
        }



        public IActionResult Upsert(int? id)
        {
            ECGPaperVM ECGPaperVM = new()
            {
                ECGPaper = new(),
                PaperChannelList = _paperChannelServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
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

                return View(ECGPaperVM);
            }
            else
            {
                ECGPaperVM.ECGPaper = _eCGPaperServices.GetFirstOrDefault(b => b.Id == id);

                return View(ECGPaperVM);

            }
            return View(ECGPaperVM);
        }

        [HttpPost]
        public IActionResult Upsert(ECGPaperVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\eCGPaper");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.ECGPaper.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.ECGPaper.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.ECGPaper.Image = fileName + extention;



                }
                if (obj.ECGPaper.Id == 0)
                {
                    _eCGPaperServices.Add(obj);
                    TempData["Success"] = "کاغذ نوار قلب با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _eCGPaperServices.Update(obj.ECGPaper);
                TempData["Success"] = "کاغذ نوار قلب با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _eCGPaperServices.GetFirstOrDefault(x => x.Id == id);
            _eCGPaperServices.Remove(obj);
            TempData["Success"] = "کاغذ نوار قلب با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


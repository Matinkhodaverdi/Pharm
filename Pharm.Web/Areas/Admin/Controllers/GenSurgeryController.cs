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
    public class GenSurgeryController : Controller
    {

        private readonly IGenSurgeryServices _genSurgery;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public GenSurgeryController(IGenSurgeryServices genSurgery,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _genSurgery = genSurgery;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<GenSurgery> genSurgeryList = _genSurgery.GetAll().ToPagedList(page ?? 1, 10);
            return View(genSurgeryList);
        }



        public IActionResult Upsert(int? id)
        {
            GenSurgeryVM genSurgeryVM = new()
            {
                GenSurgery = new(),
               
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

            if (id == null || id == 0)
            {
                
                return View(genSurgeryVM);
            }
            else
            {
                genSurgeryVM.GenSurgery = _genSurgery.GetFirstOrDefault(b => b.Id == id);
               
                return View(genSurgeryVM);

            }
            return View(genSurgeryVM);
        }

        [HttpPost]
        public IActionResult Upsert(GenSurgeryVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\genSurgerys");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.GenSurgery.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.GenSurgery.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.GenSurgery.Image = fileName + extention;



                }
                if (obj.GenSurgery.Id == 0)
                {
                    _genSurgery.Add(obj);
                    TempData["Success"] = "گن جراحی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _genSurgery.Update(obj.GenSurgery);
                TempData["Success"] = "گن جراحی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _genSurgery.GetFirstOrDefault(x => x.Id == id);
            _genSurgery.Remove(obj);
            TempData["Success"] = "گن جراحی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


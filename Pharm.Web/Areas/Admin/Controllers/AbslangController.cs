using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Enum;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AbslangController : Controller
    {

    
        private readonly IAbslangServices _abslangServices;
        private readonly IAbslangTypeServices _abslangType;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public AbslangController(IAbslangServices abslangServices, IAbslangTypeServices abslangType,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _abslangServices = abslangServices;
            _abslangType = abslangType;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Abslang> abslangList = _abslangServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(abslangList);
        }



        public IActionResult Upsert(int? id)
        {
            AbslangVM abslangVM = new()
            {
                Abslang = new(),
                AbslangTypeList = _abslangType.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryCategoryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
               
                return View(abslangVM);
            }
            else
            {
                abslangVM.Abslang = _abslangServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(abslangVM);

            }
            return View(abslangVM);
        }

        [HttpPost]
        public IActionResult Upsert(AbslangVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\abslang");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Abslang.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Abslang.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Abslang.Image = fileName + extention;



                }
                if (obj.Abslang.Id == 0)
                {
                    _abslangServices.Add(obj);
                    TempData["Success"] = "آبسلانگ با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _abslangServices.Update(obj.Abslang);
                TempData["Success"] = "آبسلانگ با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _abslangServices.GetFirstOrDefault(x => x.Id == id);
            _abslangServices.Remove(obj);
            TempData["Success"] = "آبسلانگ با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


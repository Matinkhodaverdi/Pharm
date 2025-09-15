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
    public class OstomyPasteController : Controller
    {

    
        private readonly IOstomyPasteServices _ostomyPaste;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IOstomyCategoryServices _ostomyCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public OstomyPasteController(IOstomyPasteServices ostomyPaste,ICountryCategoryServices countryCategory, IOstomyCategoryServices ostomyCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _ostomyPaste = ostomyPaste;
            _countryCategory = countryCategory;
            _ostomyCategory = ostomyCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<OstomyPaste> ostomyPasteList = _ostomyPaste.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPasteList);
        }



        public IActionResult Upsert(int? id)
        {
            OstomyPasteVM ostomyPasteVM = new()
            {
                OstomyPaste = new(),
                OstomyPasteList = _ostomyCategory.GetAll().Select(x => new SelectListItem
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
               
                return View(ostomyPasteVM);
            }
            else
            {
                ostomyPasteVM.OstomyPaste = _ostomyPaste.GetFirstOrDefault(b => b.Id == id);
                
                return View(ostomyPasteVM);

            }
            return View(ostomyPasteVM);
        }

        [HttpPost]
        public IActionResult Upsert(OstomyPasteVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\ostomyPaste");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.OstomyPaste.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.OstomyPaste.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.OstomyPaste.Image = fileName + extention;



                }
                if (obj.OstomyPaste.Id == 0)
                {
                    _ostomyPaste.Add(obj);
                    TempData["Success"] = "خمیر استومی  با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _ostomyPaste.Update(obj.OstomyPaste);
                TempData["Success"] = "خمیر استومی  با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _ostomyPaste.GetFirstOrDefault(x => x.Id == id);
            _ostomyPaste.Remove(obj);
            TempData["Success"] = "خمیر استومی  با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


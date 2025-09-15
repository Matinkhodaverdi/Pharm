using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models;
using Pharm.Models.Models.Enum;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProsthesisController : Controller
    {

    
       
        private readonly IProsthesisServices _prosthesisServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IProsthesisCategoryServices _prosthesisCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public ProsthesisController(IProsthesisServices prosthesisServices,ICountryCategoryServices countryCategory, IProsthesisCategoryServices prosthesisCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

            _prosthesisServices = prosthesisServices;
            _countryCategory = countryCategory;
            _prosthesisCategory = prosthesisCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Prosthesis> prosthesisList = _prosthesisServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(prosthesisList);
        }



        public IActionResult Upsert(int? id)
        {
            ProsthesisVM ProsthesisVM = new()
            {
                Prosthesis = new(),
                ProsthesisCategoryList = _prosthesisCategory.GetAll().Select(x => new SelectListItem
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
               
                return View(ProsthesisVM);
            }
            else
            {
                ProsthesisVM.Prosthesis = _prosthesisServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(ProsthesisVM);

            }
            return View(ProsthesisVM);
        }

        [HttpPost]
        public IActionResult Upsert(ProsthesisVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\prosthesis");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Prosthesis.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Prosthesis.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Prosthesis.Image = fileName + extention;



                }
                if (obj.Prosthesis.Id == 0)
                {
                    _prosthesisServices.Add(obj);
                    TempData["Success"] = "پروتز سینه با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _prosthesisServices.Update(obj.Prosthesis);
                TempData["Success"] = "پروتز سینه با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _prosthesisServices.GetFirstOrDefault(x => x.Id == id);
            _prosthesisServices.Remove(obj);
            TempData["Success"] = "پروتز سینه با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


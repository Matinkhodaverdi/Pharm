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
    public class GloveController : Controller
    {

    
        private readonly IGloveServices _gloveServices;
        private readonly IGlovesSizeServices _glovesSizeServices;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public GloveController(IGloveServices gloveServices, IGlovesSizeServices glovesSizeServices,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _gloveServices = gloveServices;
            _glovesSizeServices = glovesSizeServices;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<Glove> gloveList = _gloveServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(gloveList);
        }



        public IActionResult Upsert(int? id)
        {
            GloveVM gloveVM = new()
            {
                Glove = new(),
                GlovesSizeList = _glovesSizeServices.GetAll().Select(x => new SelectListItem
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
                }),
            };

            if (id == null || id == 0)
            {
               
                return View(gloveVM);
            }
            else
            {
                gloveVM.Glove = _gloveServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(gloveVM);

            }
            return View(gloveVM);
        }

        [HttpPost]
        public IActionResult Upsert(GloveVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\glove");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Glove.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Glove.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Glove.Image = fileName + extention;



                }
                if (obj.Glove.Id == 0)
                {
                    _gloveServices.Add(obj);
                    TempData["Success"] = "دستکش جراحی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _gloveServices.Update(obj.Glove);
                TempData["Success"] = "دستکش جراحی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _gloveServices.GetFirstOrDefault(x => x.Id == id);
            _gloveServices.Remove(obj);
            TempData["Success"] = "دستکش جراحی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


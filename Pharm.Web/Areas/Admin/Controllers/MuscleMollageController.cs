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
    public class MuscleMollageController : Controller
    {

    
        private readonly IMuscleMollageServices _muscleMollageServices;
        private readonly IMollageCategoryServices _mollageCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public MuscleMollageController(IMuscleMollageServices muscleMollageServices, IMollageCategoryServices mollageCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _muscleMollageServices = muscleMollageServices;
            _mollageCategory = mollageCategory;           
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<MuscleMollage> muscleMollageList = _muscleMollageServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(muscleMollageList);
        }



        public IActionResult Upsert(int? id)
        {
            MuscleMollageVM muscleMollageVM = new()
            {
                MuscleMollage = new(),
                MollageList = _mollageCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
               
            };

            if (id == null || id == 0)
            {
               
                return View(muscleMollageVM);
            }
            else
            {
                muscleMollageVM.MuscleMollage = _muscleMollageServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(muscleMollageVM);

            }
            return View(muscleMollageVM);
        }

        [HttpPost]
        public IActionResult Upsert(MuscleMollageVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\muscleMollage");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.MuscleMollage.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.MuscleMollage.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.MuscleMollage.Image = fileName + extention;



                }
                if (obj.MuscleMollage.Id == 0)
                {
                    _muscleMollageServices.Add(obj);
                    TempData["Success"] = "مولاژ عضلانی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _muscleMollageServices.Update(obj.MuscleMollage);
                TempData["Success"] = "مولاژ عضلانی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _muscleMollageServices.GetFirstOrDefault(x => x.Id == id);
            _muscleMollageServices.Remove(obj);
            TempData["Success"] = "مولاژ عضلانی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


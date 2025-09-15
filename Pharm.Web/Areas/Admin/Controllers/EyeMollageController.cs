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
    public class EyeMollageController : Controller
    {

    
        private readonly IEyeMollageServices _eyeMollageServices;
        private readonly IMollageCategoryServices _mollageCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public EyeMollageController(IEyeMollageServices eyeMollageServices, IMollageCategoryServices mollageCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _eyeMollageServices = eyeMollageServices;
            _mollageCategory = mollageCategory;
           
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<EyeMollage> eyeMollageList = _eyeMollageServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(eyeMollageList);
        }



        public IActionResult Upsert(int? id)
        {
            EyeMollageVM eyeMollageVM = new()
            {
                EyeMollage = new(),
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
               
                return View(eyeMollageVM);
            }
            else
            {
                eyeMollageVM.EyeMollage = _eyeMollageServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(eyeMollageVM);

            }
            return View(eyeMollageVM);
        }

        [HttpPost]
        public IActionResult Upsert(EyeMollageVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\eyeMollage");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.EyeMollage.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.EyeMollage.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.EyeMollage.Image = fileName + extention;



                }
                if (obj.EyeMollage.Id == 0)
                {
                    _eyeMollageServices.Add(obj);
                    TempData["Success"] = "مولاژ چشم با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _eyeMollageServices.Update(obj.EyeMollage);
                TempData["Success"] = "مولاژ چشم با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _eyeMollageServices.GetFirstOrDefault(x => x.Id == id);
            _eyeMollageServices.Remove(obj);
            TempData["Success"] = "مولاژ چشم با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


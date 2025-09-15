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
    public class MollageBreathingController : Controller
    {

    
        private readonly IMollageBreathingServices _mollageBreathingServices;
        private readonly IMollageCategoryServices _mollageCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public MollageBreathingController(IMollageBreathingServices mollageBreathingServices, IMollageCategoryServices mollageCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _mollageBreathingServices = mollageBreathingServices;
            _mollageCategory = mollageCategory;
           
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<MollageBreathing> MollageBreathingList = _mollageBreathingServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(MollageBreathingList);
        }



        public IActionResult Upsert(int? id)
        {
            MollageBreathingVM mollageBreathingVM = new()
            {
                MollageBreathing = new(),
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
               
                return View(mollageBreathingVM);
            }
            else
            {
                mollageBreathingVM.MollageBreathing = _mollageBreathingServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(mollageBreathingVM);

            }
            return View(mollageBreathingVM);
        }

        [HttpPost]
        public IActionResult Upsert(MollageBreathingVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\mollageBreathing");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.MollageBreathing.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.MollageBreathing.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.MollageBreathing.Image = fileName + extention;



                }
                if (obj.MollageBreathing.Id == 0)
                {
                    _mollageBreathingServices.Add(obj);
                    TempData["Success"] = "مولاژ تنفسی با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _mollageBreathingServices.Update(obj.MollageBreathing);
                TempData["Success"] = "مولاژ تنفسی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _mollageBreathingServices.GetFirstOrDefault(x => x.Id == id);
            _mollageBreathingServices.Remove(obj);
            TempData["Success"] = "مولاژ تنفسی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


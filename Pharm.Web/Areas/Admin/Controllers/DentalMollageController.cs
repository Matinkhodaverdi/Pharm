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
    public class DentalMollageController : Controller
    {

    
        private readonly IDentalMollageServices _dentalMollageServices;
        private readonly IMollageCategoryServices _mollageCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public DentalMollageController(IDentalMollageServices dentalMollageServices, IMollageCategoryServices mollageCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _dentalMollageServices = dentalMollageServices;
            _mollageCategory = mollageCategory;
           
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<DentalMollage> dentalMollageList = _dentalMollageServices.GetAll().ToPagedList(page ?? 1 , 10);
            return View(dentalMollageList);
        }



        public IActionResult Upsert(int? id)
        {
            DentalMollageVM dentalMollageVM = new()
            {
                DentalMollage = new(),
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
               
                return View(dentalMollageVM);
            }
            else
            {
                dentalMollageVM.DentalMollage = _dentalMollageServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(dentalMollageVM);

            }
            return View(dentalMollageVM);
        }

        [HttpPost]
        public IActionResult Upsert(DentalMollageVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\dentalMollage");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.DentalMollage.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.DentalMollage.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.DentalMollage.Image = fileName + extention;



                }
                if (obj.DentalMollage.Id == 0)
                {
                    _dentalMollageServices.Add(obj);
                    TempData["Success"] = "مولاژ دندان با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _dentalMollageServices.Update(obj.DentalMollage);
                TempData["Success"] = "مولاژ دندان با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _dentalMollageServices.GetFirstOrDefault(x => x.Id == id);
            _dentalMollageServices.Remove(obj);
            TempData["Success"] = "مولاژ دندان با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


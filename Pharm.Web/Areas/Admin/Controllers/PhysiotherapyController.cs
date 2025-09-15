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
    public class PhysiotherapyController : Controller
    {


        private readonly IPhysiotherapyCategoryServices _physiotherapyServicesCategory;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IPhysiotherapyServices _physiotherapyServices;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
        

        public PhysiotherapyController(IPhysiotherapyCategoryServices physiotherapyCategory,ICountryCategoryServices countryCategory, IPhysiotherapyServices physiotherapyServices, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {

           
            _physiotherapyServicesCategory = physiotherapyCategory;
            _countryCategory = countryCategory;
            _physiotherapyServices = physiotherapyServices;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
           
        }
        public IActionResult Index(int? page)
        {
           
            IEnumerable<Physiotherapy> physiotherapyList = _physiotherapyServices.GetAll().ToPagedList(page ?? 1, 10);

            return View(physiotherapyList);
        }



        public IActionResult Upsert(int? id)
        {
            PhysiotherapyVM PhysiotherapyVM = new()
            {
                Physiotherapy = new(),
                PhysiotherapyCategoryList = _physiotherapyServicesCategory.GetAll().Select(x => new SelectListItem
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
               
                return View(PhysiotherapyVM);
            }
            else
            {
                PhysiotherapyVM.Physiotherapy = _physiotherapyServices.GetFirstOrDefault(b => b.Id == id);
                
                return View(PhysiotherapyVM);

            }
            return View(PhysiotherapyVM);
        }

        [HttpPost]
        public IActionResult Upsert(PhysiotherapyVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\physiotherapy");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.Physiotherapy.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Physiotherapy.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.Physiotherapy.Image = fileName + extention;



                }
                if (obj.Physiotherapy.Id == 0)
                {
                    _physiotherapyServices.Add(obj);
                    TempData["Success"] = "فیزیوتراپی با موفقیت ایجاد شد";
                
                    return RedirectToAction("Index");
                }
                else _physiotherapyServices.Update(obj.Physiotherapy);
                TempData["Success"] = "فیزیوتراپی با موفقیت ویرایش شد";
               
                return RedirectToAction("Index");
            }
           
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _physiotherapyServices.GetFirstOrDefault(x => x.Id == id);
            _physiotherapyServices.Remove(obj);
            TempData["Success"] = "فیزیوتراپی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


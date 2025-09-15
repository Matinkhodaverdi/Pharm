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
    public class PatientMattressController : Controller
    {

    
        private readonly IPatientMattressServices _patientMattress;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public PatientMattressController(IPatientMattressServices patientMattress,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _patientMattress = patientMattress;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<PatientMattress> PatientMattressList = _patientMattress.GetAll().ToPagedList(page ?? 1 , 10);
            return View(PatientMattressList);
        }



        public IActionResult Upsert(int? id)
        {
            PatientMattressVM  patientMattressVM = new()
            {
                PatientMattress = new(),
               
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
               
                return View(patientMattressVM);
            }
            else
            {
                patientMattressVM.PatientMattress = _patientMattress.GetFirstOrDefault(b => b.Id == id);
                
                return View(patientMattressVM);

            }
            return View(patientMattressVM);
        }

        [HttpPost]
        public IActionResult Upsert(PatientMattressVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\patientMattress");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.PatientMattress.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.PatientMattress.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.PatientMattress.Image = fileName + extention;



                }
                if (obj.PatientMattress.Id == 0)
                {
                    _patientMattress.Add(obj);
                    TempData["Success"] = "زیرانداز بیمار با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _patientMattress.Update(obj.PatientMattress);
                TempData["Success"] = "زیرانداز بیمار با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _patientMattress.GetFirstOrDefault(x => x.Id == id);
            _patientMattress.Remove(obj);
            TempData["Success"] = "زیرانداز بیمار با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


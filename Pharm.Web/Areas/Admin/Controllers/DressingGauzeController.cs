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
    public class DressingGauzeController : Controller
    {

    
        private readonly IDressingGauzeServices _dressingGauze;
        private readonly ICountryCategoryServices _countryCategory;
        private readonly IBrandServices _brandServices;
        private readonly IWebHostEnvironment _hostEnvironment;
      

        public DressingGauzeController(IDressingGauzeServices dressingGauze,ICountryCategoryServices countryCategory, IBrandServices brandServices,
            IWebHostEnvironment hostEnvironment)
        {


            _dressingGauze = dressingGauze;
            _countryCategory = countryCategory;
            _brandServices = brandServices;
            _hostEnvironment = hostEnvironment;
            
        }

        public IActionResult Index(int? page)
        {
            IEnumerable<DressingGauze> dressingGauzeList = _dressingGauze.GetAll().ToPagedList(page ?? 1 , 10);
            return View(dressingGauzeList);
        }



        public IActionResult Upsert(int? id)
        {
            DressingGauzeVM dressingGauzeVM = new()
            {
                DressingGauze = new(),
              
                BrandList = _brandServices.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                CountryList = _countryCategory.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
               
                return View(dressingGauzeVM);
            }
            else
            {
                dressingGauzeVM.DressingGauze = _dressingGauze.GetFirstOrDefault(b => b.Id == id);
                
                return View(dressingGauzeVM);

            }
            return View(dressingGauzeVM);
        }

        [HttpPost]
        public IActionResult Upsert(DressingGauzeVM obj, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString();
                    var uploads = Path.Combine(wwwRootPath, @"images\dressingGauze");
                    var extention = Path.GetExtension(file.FileName);

                    if (obj.DressingGauze.Image != null)
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.DressingGauze.Image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var filestreams = new FileStream(Path.Combine(uploads, fileName + extention), FileMode.Create))
                    {
                        file.CopyTo(filestreams);
                    }

                    obj.DressingGauze.Image = fileName + extention;



                }
                if (obj.DressingGauze.Id == 0)
                {
                    _dressingGauze.Add(obj);
                    TempData["Success"] = "گاز پانسمان با موفقیت ایجاد شد";
                    return RedirectToAction("Index");
                }
                else _dressingGauze.Update(obj.DressingGauze);
                TempData["Success"] = "گاز پانسمان با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _dressingGauze.GetFirstOrDefault(x => x.Id == id);
            _dressingGauze.Remove(obj);
            TempData["Success"] = "گاز پانسمان با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


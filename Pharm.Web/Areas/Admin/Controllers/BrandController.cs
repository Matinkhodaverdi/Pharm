using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using X.PagedList;


namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        private readonly IBrandServices _brandServices;

        public BrandController(IBrandServices brandServices)
        {
            _brandServices = brandServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<Brand> brandList = _brandServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(brandList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Brand obj)
        {
            if (ModelState.IsValid)
            {
                _brandServices.Add(obj);
                TempData["Success"] = " برند با موفقیت ایجاد شد";
                return RedirectToAction("Index");
            }

            return View(obj);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var BrandFromDbFirst = _brandServices.GetFirstOrDefault(b => b.Id == id);
            if (BrandFromDbFirst == null)
            {

                return NotFound();
            }

            return View(BrandFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(Brand obj)
        {
            if (ModelState.IsValid)
            {
                _brandServices.Update(obj);
                TempData["Success"] = " برند با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _brandServices.GetFirstOrDefault(x => x.Id == id);
            _brandServices.Remove(obj);
            TempData["Success"] = " برند با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}


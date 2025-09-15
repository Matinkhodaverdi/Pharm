using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PressureCategoryController : Controller
    {

        private readonly IPressureCategoryServices _pressureCategory;
        public PressureCategoryController(IPressureCategoryServices pressureCategory)
        {

            _pressureCategory = pressureCategory;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<PressureCategory> pressureCategoryList = _pressureCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(pressureCategoryList);
        }



        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult Create(PressureCategory obj)
        {
            if (ModelState.IsValid)
            {
                _pressureCategory.Add(obj);
                TempData["Success"] = "دسته بندی فشارسنج با موفقیت ایجاد شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // GET
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var PressureCategoryFromDbFirst = _pressureCategory.GetFirstOrDefault(x => x.Id == id);

            if (PressureCategoryFromDbFirst == null)
            {
                return NotFound();
            }
            return View(PressureCategoryFromDbFirst);
        }

        // POST
        [HttpPost]
        public IActionResult Edit(PressureCategory obj)
        {

            if (ModelState.IsValid)
            {
                _pressureCategory.Update(obj);
                TempData["Success"] = "دسته بندی فشارسنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _pressureCategory.GetFirstOrDefault(x => x.Id == id);
            _pressureCategory.Remove(obj);
            TempData["Success"] = "دسته بندی فشارسنج با موفقیت حذف شد";
            return RedirectToAction("Index");

        }



    }
}
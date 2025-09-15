using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;


namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BloodSugarCategoryController : Controller
    {
        private readonly IBloodSugarCategoryServices _bloodSugarCategory;

        public BloodSugarCategoryController(IBloodSugarCategoryServices bloodSugarCategory)
        {
            _bloodSugarCategory = bloodSugarCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<BloodSugarCategory> BloodSugarCategoryList = _bloodSugarCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(BloodSugarCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BloodSugarCategory obj)
        {
            if (ModelState.IsValid)
            {
                _bloodSugarCategory.Add(obj);
                TempData["Success"] = "دسته بندی قند سنج با موفقیت ایجاد شد";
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
            var BloodSugarCategoryFromDbFirst = _bloodSugarCategory.GetFirstOrDefault(b => b.Id == id);
            if (BloodSugarCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(BloodSugarCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(BloodSugarCategory obj)
        {
            if (ModelState.IsValid)
            {
                _bloodSugarCategory.Update(obj);
                TempData["Success"] = "دسته بندی قند سنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _bloodSugarCategory.GetFirstOrDefault(x => x.Id == id);
            _bloodSugarCategory.Remove(obj);
            TempData["Success"] = "دسته بندی قند سنج با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

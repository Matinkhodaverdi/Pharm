using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FumigationCategoryController : Controller
    {
        private readonly IFumigationCategoryServices _fumigationCategory;

        public FumigationCategoryController(IFumigationCategoryServices fumigationCategory)
        {
            _fumigationCategory = fumigationCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<FumigationCategory> FumigationCategoryList = _fumigationCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(FumigationCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(FumigationCategory obj)
        {
            if (ModelState.IsValid)
            {
                _fumigationCategory.Add(obj);
                TempData["Success"] = "دسته بندی دستگاه بخور با موفقیت ایجاد شد";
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
            var FumigationCategoryFromDbFirst = _fumigationCategory.GetFirstOrDefault(b => b.Id == id);
            if (FumigationCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(FumigationCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(FumigationCategory obj)
        {
            if (ModelState.IsValid)
            {
                _fumigationCategory.Update(obj);
                TempData["Success"] = "دسته بندی دستگاه بخور با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _fumigationCategory.GetFirstOrDefault(x => x.Id == id);
            _fumigationCategory.Remove(obj);
            TempData["Success"] = "دسته بندی دستگاه بخور با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

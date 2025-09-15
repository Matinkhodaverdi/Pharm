using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OstomyPasteCategoryController : Controller
    {
        private readonly IOstomyCategoryServices _ostomyCategory;

        public OstomyPasteCategoryController(IOstomyCategoryServices ostomyCategory)
        {
            
            _ostomyCategory = ostomyCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<OstomyPasteCategory> ostomyPasteCategoryList = _ostomyCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPasteCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(OstomyPasteCategory obj)
        {
            if (ModelState.IsValid)
            {
                _ostomyCategory.Add(obj);
                TempData["Success"] = "دسته بندی خمیر استومی  با موفقیت ایجاد شد";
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
            var OstomyPasteCategoryFromDbFirst = _ostomyCategory.GetFirstOrDefault(b => b.Id == id);
            if (OstomyPasteCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(OstomyPasteCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(OstomyPasteCategory obj)
        {
            if (ModelState.IsValid)
            {
                _ostomyCategory.Update(obj);
                TempData["Success"] = "دسته بندی خمیر استومی  با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _ostomyCategory.GetFirstOrDefault(x => x.Id == id);
            _ostomyCategory.Remove(obj);
            TempData["Success"] = "دسته بندی خمیر استومی  با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

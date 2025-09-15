using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PurificationCategoryController : Controller
    {
        private readonly IPurificationCategoryServices _purificationCategory;

        public PurificationCategoryController(IPurificationCategoryServices purificationCategory)
        {
            _purificationCategory = purificationCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<PurificationCategory>   purificationCategoryList = _purificationCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(purificationCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(PurificationCategory obj)
        {
            if (ModelState.IsValid)
            {
                _purificationCategory.Add(obj);
                TempData["Success"] = "دسته بندی  تصفیه هوا با موفقیت ایجاد شد";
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
            var PurificationCategoryFromDbFirst = _purificationCategory.GetFirstOrDefault(b => b.Id == id);
            if (PurificationCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(PurificationCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(PurificationCategory obj)
        {
            if (ModelState.IsValid)
            {
                _purificationCategory.Update(obj);
                TempData["Success"] = "دسته بندی  تصفیه هوا با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _purificationCategory.GetFirstOrDefault(x => x.Id == id);
            _purificationCategory.Remove(obj);
            TempData["Success"] = "دسته بندی  تصفیه هوا با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TioletCategoryController : Controller
    {
        private readonly ITioletCategoryServices _tioletCategory;

        public TioletCategoryController(ITioletCategoryServices tioletCategory)
        {
            _tioletCategory = tioletCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<TioletCategory> tioletCategoryList = _tioletCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(tioletCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TioletCategory obj)
        {
            if (ModelState.IsValid)
            {
                _tioletCategory.Add(obj);
                TempData["Success"] = "دسته بندی توالت فرنگی با موفقیت ایجاد شد";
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
            var TioletCategoryFromDbFirst = _tioletCategory.GetFirstOrDefault(b => b.Id == id);
            if (TioletCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(TioletCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(TioletCategory obj)
        {
            if (ModelState.IsValid)
            {
                _tioletCategory.Update(obj);
                TempData["Success"] = "دسته بندی توالت فرنگی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _tioletCategory.GetFirstOrDefault(x => x.Id == id);
            _tioletCategory.Remove(obj);
            TempData["Success"] = "دسته بندی توالت فرنگی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

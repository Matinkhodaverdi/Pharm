using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SizeCategoryController : Controller
    {
        private readonly ISizeCategoryServices _sizeCategory;

        public SizeCategoryController(ISizeCategoryServices sizeCategory)
        {
            _sizeCategory = sizeCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<SizeCategory> sizeCategoryList = _sizeCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(sizeCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(SizeCategory obj)
        {
            if (ModelState.IsValid)
            {
                _sizeCategory.Add(obj);
                TempData["Success"] = "دسته بندی سایز با موفقیت ایجاد شد";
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
            var SizeCategoryFromDbFirst = _sizeCategory.GetFirstOrDefault(b => b.Id == id);
            if (SizeCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(SizeCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(SizeCategory obj)
        {
            if (ModelState.IsValid)
            {
                _sizeCategory.Update(obj);
                TempData["Success"] = "دسته بندی سایز با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _sizeCategory.GetFirstOrDefault(x => x.Id == id);
            _sizeCategory.Remove(obj);
            TempData["Success"] = "دسته بندی سایز با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

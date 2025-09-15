using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OptometryCategoryController : Controller
    {
        private readonly IOptometryCategoryServices _optometryCategory;

        public OptometryCategoryController(IOptometryCategoryServices optometryCategory)
        {
            _optometryCategory = optometryCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<OptometryCategory> OptometryCategoryList = _optometryCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(OptometryCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(OptometryCategory obj)
        {
            if (ModelState.IsValid)
            {
                _optometryCategory.Add(obj);
                TempData["Success"] = "دسته بندی بینایی سنجی با موفقیت ایجاد شد";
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
            var OptometryCategoryFromDbFirst = _optometryCategory.GetFirstOrDefault(b => b.Id == id);
            if (OptometryCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(OptometryCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(OptometryCategory obj)
        {
            if (ModelState.IsValid)
            {
                _optometryCategory.Update(obj);
                TempData["Success"] = "دسته بندی بینایی سنجی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _optometryCategory.GetFirstOrDefault(x => x.Id == id);
            _optometryCategory.Remove(obj);
            TempData["Success"] = "دسته بندی بینایی سنجی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

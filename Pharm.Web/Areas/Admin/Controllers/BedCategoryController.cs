using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BedCategoryController : Controller
    {
        private readonly IBedCategoryServices _bedCategory;

        public BedCategoryController(IBedCategoryServices bedCategory)
        {
            _bedCategory = bedCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<BedCategory> bedCategoryList = _bedCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(bedCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BedCategory obj)
        {
            if (ModelState.IsValid)
            {
                _bedCategory.Add(obj);
                TempData["Success"] = "دسته بندی تخت پزشکی با موفقیت ایجاد شد";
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
            var BedCategoryFromDbFirst = _bedCategory.GetFirstOrDefault(b => b.Id == id);
            if (BedCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(BedCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(BedCategory obj)
        {
            if (ModelState.IsValid)
            {
                _bedCategory.Update(obj);
                TempData["Success"] = "دسته بندی تخت پزشکی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _bedCategory.GetFirstOrDefault(x => x.Id == id);
            _bedCategory.Remove(obj);
            TempData["Success"] = "دسته بندی تخت پزشکی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

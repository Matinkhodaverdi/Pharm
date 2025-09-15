using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LiftCategoryController : Controller
    {
        private readonly ILiftCategoryServices _liftCategory;

        public LiftCategoryController(ILiftCategoryServices liftCategory)
        {
            _liftCategory = liftCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<LiftCategory> liftCategoryList = _liftCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(liftCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(LiftCategory obj)
        {
            if (ModelState.IsValid)
            {
                _liftCategory.Add(obj);
                TempData["Success"] = "دسته بندی بالابر با موفقیت ایجاد شد";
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
            var LiftCategoryFromDbFirst = _liftCategory.GetFirstOrDefault(b => b.Id == id);
            if (LiftCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(LiftCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(LiftCategory obj)
        {
            if (ModelState.IsValid)
            {
                _liftCategory.Update(obj);
                TempData["Success"] = "دسته بندی بالابر با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _liftCategory.GetFirstOrDefault(x => x.Id == id);
            _liftCategory.Remove(obj);
            TempData["Success"] = "دسته بندی بالابر با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

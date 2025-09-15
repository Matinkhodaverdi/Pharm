using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlimmingBeltCategoryController : Controller
    {
        private readonly ISlimmingBeltCategoryServices _slimmingBeltCategory;

        public SlimmingBeltCategoryController(ISlimmingBeltCategoryServices slimmingBeltCategory)
        {
            _slimmingBeltCategory = slimmingBeltCategory;
        }


        public IActionResult Index(int? page)
        {
            IEnumerable<SlimmingBeltCategory> slimmingBeltsList = _slimmingBeltCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(slimmingBeltsList);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(SlimmingBeltCategory obj)
        {
            if (ModelState.IsValid)
            {
                _slimmingBeltCategory.Add(obj);
                TempData["Success"] = "دسته بندی کمربند لاغری با موفقیت ایجاد شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Edit(int id)
        {
            if (id == 0 || id == null)
            {
                return NotFound();
            }
            var SlimmingBeltCategoryFromDbFirst = _slimmingBeltCategory.GetFirstOrDefault(x => x.Id == id);
            if (SlimmingBeltCategoryFromDbFirst == null)
            {
                return NotFound();
            }
            return View(SlimmingBeltCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(SlimmingBeltCategory obj)
        {
            if (ModelState.IsValid)
            {
                _slimmingBeltCategory.Update(obj);
                TempData["Success"] = "دسته بندی کمربند لاغری با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }


        public IActionResult Delete(int? id)
        {
            var obj = _slimmingBeltCategory.GetFirstOrDefault(x => x.Id == id);
            _slimmingBeltCategory.Remove(obj);
            TempData["Success"] = "دسته بندی کمربند لاغری با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

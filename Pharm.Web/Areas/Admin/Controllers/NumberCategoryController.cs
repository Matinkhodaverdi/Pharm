using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NumberCategoryController : Controller
    {
        private readonly INumberCategoryServices _numberCategory;

        public NumberCategoryController(INumberCategoryServices numberCategory)
        {
            _numberCategory = numberCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<NumberCategory> NumberCategoryList = _numberCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(NumberCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(NumberCategory obj)
        {
            if (ModelState.IsValid)
            {
                _numberCategory.Add(obj);
                TempData["Success"] = "دسته بندی  تعداد در بسته با موفقیت ایجاد شد";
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
            var NumberCategoryFromDbFirst = _numberCategory.GetFirstOrDefault(b => b.Id == id);
            if (NumberCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(NumberCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(NumberCategory obj)
        {
            if (ModelState.IsValid)
            {
                _numberCategory.Update(obj);
                TempData["Success"] = "دسته بندی  تعداد در بسته با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _numberCategory.GetFirstOrDefault(x => x.Id == id);
            _numberCategory.Remove(obj);
            TempData["Success"] = "دسته بندی  تعداد در بسته با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

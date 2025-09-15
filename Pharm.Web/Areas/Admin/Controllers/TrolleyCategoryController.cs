using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TrolleyCategoryController : Controller
    {
        private readonly ITrolleyCategoryServices _trolleyCategory;

        public TrolleyCategoryController(ITrolleyCategoryServices trolleyCategory)
        {
            _trolleyCategory = trolleyCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<TrolleyCategory> trolleyCategoryList = _trolleyCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(trolleyCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TrolleyCategory obj)
        {
            if (ModelState.IsValid)
            {
                _trolleyCategory.Add(obj);
                TempData["Success"] = "دسته بندی ترالی با موفقیت ایجاد شد";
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
            var TrolleyCategoryFromDbFirst = _trolleyCategory.GetFirstOrDefault(b => b.Id == id);
            if (TrolleyCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(TrolleyCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(TrolleyCategory obj)
        {
            if (ModelState.IsValid)
            {
                _trolleyCategory.Update(obj);
                TempData["Success"] = "دسته بندی ترالی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _trolleyCategory.GetFirstOrDefault(x => x.Id == id);
            _trolleyCategory.Remove(obj);
            TempData["Success"] = "دسته بندی ترالی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

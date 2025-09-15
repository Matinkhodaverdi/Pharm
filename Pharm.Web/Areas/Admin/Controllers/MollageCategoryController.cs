using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MollageCategoryController : Controller
    {
        private readonly IMollageCategoryServices _mollageCategory;

        public MollageCategoryController(IMollageCategoryServices mollageCategory)
        {
            _mollageCategory = mollageCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<MollageCategory> mollageCategoryList = _mollageCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(mollageCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(MollageCategory obj)
        {
            if (ModelState.IsValid)
            {
                _mollageCategory.Add(obj);
                TempData["Success"] = " مولاژ با موفقیت ایجاد شد";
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
            var MollageCategoryFromDbFirst = _mollageCategory.GetFirstOrDefault(b => b.Id == id);
            if (MollageCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(MollageCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(MollageCategory obj)
        {
            if (ModelState.IsValid)
            {
                _mollageCategory.Update(obj);
                TempData["Success"] = " مولاژ با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _mollageCategory.GetFirstOrDefault(x => x.Id == id);
            _mollageCategory.Remove(obj);
            TempData["Success"] = " مولاژ با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

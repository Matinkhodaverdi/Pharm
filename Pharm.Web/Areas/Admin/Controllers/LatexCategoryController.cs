using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LatexCategoryController : Controller
    {
        private readonly ILatexCategoryServices _latexCategory;

        public LatexCategoryController(ILatexCategoryServices latexCategory)
        {
            _latexCategory = latexCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<LatexCategory> latexCategoryList = _latexCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(latexCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(LatexCategory obj)
        {
            if (ModelState.IsValid)
            {
                _latexCategory.Add(obj);
                TempData["Success"] = "دسته بندی دستکش لاتکس با موفقیت ایجاد شد";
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
            var LatexCategoryFromDbFirst = _latexCategory.GetFirstOrDefault(b => b.Id == id);
            if (LatexCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(LatexCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(LatexCategory obj)
        {
            if (ModelState.IsValid)
            {
                _latexCategory.Update(obj);
                TempData["Success"] = "دسته بندی دستکش لاتکس با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _latexCategory.GetFirstOrDefault(x => x.Id == id);
            _latexCategory.Remove(obj);
            TempData["Success"] = "دسته بندی دستکش لاتکس با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OxygenGeneratorCategoryController : Controller
    {
        private readonly IOxygenGeneratorCategoryServices _oxygenGeneratorCategory;

        public OxygenGeneratorCategoryController(IOxygenGeneratorCategoryServices oxygenGeneratorCategory)
        {
            _oxygenGeneratorCategory = oxygenGeneratorCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<OxygenGeneratorCategory> oxygenGeneratorCategoryList = _oxygenGeneratorCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(oxygenGeneratorCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(OxygenGeneratorCategory obj)
        {
            if (ModelState.IsValid)
            {
                _oxygenGeneratorCategory.Add(obj);
                TempData["Success"] = "دسته بندی اکسیژن ساز با موفقیت ایجاد شد";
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
            var OxygenGeneratorCategoryFromDbFirst = _oxygenGeneratorCategory.GetFirstOrDefault(b => b.Id == id);
            if (OxygenGeneratorCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(OxygenGeneratorCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(OxygenGeneratorCategory obj)
        {
            if (ModelState.IsValid)
            {
                _oxygenGeneratorCategory.Update(obj);
                TempData["Success"] = "دسته بندی اکسیژن ساز با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _oxygenGeneratorCategory.GetFirstOrDefault(x => x.Id == id);
            _oxygenGeneratorCategory.Remove(obj);
            TempData["Success"] = "دسته بندی اکسیژن ساز با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

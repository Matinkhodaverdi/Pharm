using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;


namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThermometerCategoryController : Controller
    {
        private readonly IThermometerCategoryServices _thermometerCategory;

        public ThermometerCategoryController(IThermometerCategoryServices thermometerCategory)
        {
            _thermometerCategory = thermometerCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<ThermometerCategory> thermometerCategoryList = _thermometerCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(thermometerCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ThermometerCategory obj)
        {
            if (ModelState.IsValid)
            {
                _thermometerCategory.Add(obj);
                TempData["Success"] = "دسته بندی تب سنج با موفقیت ایجاد شد";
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
            var ThermometerCategoryFromDbFirst = _thermometerCategory.GetFirstOrDefault(b => b.Id == id);
            if (ThermometerCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(ThermometerCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(ThermometerCategory obj)
        {
            if (ModelState.IsValid)
            {
                _thermometerCategory.Update(obj);
                TempData["Success"] = "دسته بندی تب سنج با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _thermometerCategory.GetFirstOrDefault(x => x.Id == id);
            _thermometerCategory.Remove(obj);
            TempData["Success"] = "دسته بندی تب سنج با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

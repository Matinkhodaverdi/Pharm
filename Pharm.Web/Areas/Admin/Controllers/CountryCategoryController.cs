using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CountryCategoryController : Controller
    {
        private readonly ICountryCategoryServices _countryCategory;

        public CountryCategoryController(ICountryCategoryServices countryCategory)
        {
            _countryCategory = countryCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<CountryCategory> countryCategoryList = _countryCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(countryCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CountryCategory obj)
        {
            if (ModelState.IsValid)
            {
                _countryCategory.Add(obj);
                TempData["Success"] = "کشور ساخت با موفقیت ایجاد شد";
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
            var CountryCategoryFromDbFirst = _countryCategory.GetFirstOrDefault(b => b.Id == id);
            if (CountryCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(CountryCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(CountryCategory obj)
        {
            if (ModelState.IsValid)
            {
                _countryCategory.Update(obj);
                TempData["Success"] = "کشور ساخت با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _countryCategory.GetFirstOrDefault(x => x.Id == id);
            _countryCategory.Remove(obj);
            TempData["Success"] = "کشور ساخت با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

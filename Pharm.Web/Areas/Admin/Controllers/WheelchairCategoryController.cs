using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WheelchairCategoryController : Controller
    {
        private readonly IWheelchairCategoryServices _wheelchairCategory;

        public WheelchairCategoryController(IWheelchairCategoryServices wheelchairCategory)
        {
            _wheelchairCategory = wheelchairCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<WheelchairCategory> CategoryWheelchairList = _wheelchairCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(CategoryWheelchairList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(WheelchairCategory obj)
        {
            if (ModelState.IsValid)
            {
                _wheelchairCategory.Add(obj);
                TempData["Success"] = "دسته بندی ویلچر با موفقیت ایجاد شد";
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
            var CategoryWheelchairFromDbFirst = _wheelchairCategory.GetFirstOrDefault(b => b.Id == id);
            if (CategoryWheelchairFromDbFirst == null)
            {

                return NotFound();
            }

            return View(CategoryWheelchairFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(WheelchairCategory obj)
        {
            if (ModelState.IsValid)
            {
                _wheelchairCategory.Update(obj);
                TempData["Success"] = "دسته بندی ویلچر با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _wheelchairCategory.GetFirstOrDefault(x => x.Id == id);
            _wheelchairCategory.Remove(obj);
            TempData["Success"] = "دسته بندی ویلچر با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

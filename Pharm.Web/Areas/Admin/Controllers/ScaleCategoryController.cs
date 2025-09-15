using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ScaleCategoryController : Controller
    {
        private readonly IScaleCategoryServices _scaleCategoryServices;

        public ScaleCategoryController(IScaleCategoryServices scaleCategoryServices)
        {
            _scaleCategoryServices = scaleCategoryServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<ScaleCategory> ScaleCategoryList = _scaleCategoryServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(ScaleCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ScaleCategory obj)
        {
            if (ModelState.IsValid)
            {
                _scaleCategoryServices.Add(obj);
                TempData["Success"] = "دسته بندی ترازو با موفقیت ایجاد شد";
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
            var ScaleCategoryFromDbFirst = _scaleCategoryServices.GetFirstOrDefault(b => b.Id == id);
            if (ScaleCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(ScaleCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(ScaleCategory obj)
        {
            if (ModelState.IsValid)
            {
                _scaleCategoryServices.Update(obj);
                TempData["Success"] = "دسته بندی ترازو با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _scaleCategoryServices.GetFirstOrDefault(x => x.Id == id);
            _scaleCategoryServices.Remove(obj);
            TempData["Success"] = "دسته بندی ترازو با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SurgicalBraCategoryController : Controller
    {
        private readonly ISurgicalBraCategoryServices _surgicalBraCategory;

        public SurgicalBraCategoryController(ISurgicalBraCategoryServices surgicalBraCategory)
        {
            _surgicalBraCategory = surgicalBraCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<SurgicalBraCategory> surgicalBraCategoryList = _surgicalBraCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(surgicalBraCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(SurgicalBraCategory obj)
        {
            if (ModelState.IsValid)
            {
                _surgicalBraCategory.Add(obj);
                TempData["Success"] = "دسته بندی سوتین بعد از جراحی با موفقیت ایجاد شد";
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
            var SurgicalBraCategoryFromDbFirst = _surgicalBraCategory.GetFirstOrDefault(b => b.Id == id);
            if (SurgicalBraCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(SurgicalBraCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(SurgicalBraCategory obj)
        {
            if (ModelState.IsValid)
            {
                _surgicalBraCategory.Update(obj);
                TempData["Success"] = "دسته بندی سوتین بعد از جراحی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _surgicalBraCategory.GetFirstOrDefault(x => x.Id == id);
            _surgicalBraCategory.Remove(obj);
            TempData["Success"] = "دسته بندی سوتین بعد از جراحی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

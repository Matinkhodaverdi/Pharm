using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OstomyPowderSizeController : Controller
    {
        private readonly IOstomyPowderSizeServices _ostomyPowderSize;

        public OstomyPowderSizeController(IOstomyPowderSizeServices ostomyPowderSize)
        {
            _ostomyPowderSize = ostomyPowderSize;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<OstomyPowderSize> ostomyPowderSizeList = _ostomyPowderSize.GetAll().ToPagedList(page ?? 1, 10);
            return View(ostomyPowderSizeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(OstomyPowderSize obj)
        {
            if (ModelState.IsValid)
            {
                _ostomyPowderSize.Add(obj);
                TempData["Success"] = "سایز پودر استومی با موفقیت ایجاد شد";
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
            var OstomyPowderSizeFromDbFirst = _ostomyPowderSize.GetFirstOrDefault(b => b.Id == id);
            if (OstomyPowderSizeFromDbFirst == null)
            {

                return NotFound();
            }

            return View(OstomyPowderSizeFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(OstomyPowderSize obj)
        {
            if (ModelState.IsValid)
            {
                _ostomyPowderSize.Update(obj);
                TempData["Success"] = "سایز پودر استومی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _ostomyPowderSize.GetFirstOrDefault(x => x.Id == id);
            _ostomyPowderSize.Remove(obj);
            TempData["Success"] = "سایز پودر استومی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UrostomBagSizeController : Controller
    {
        private readonly IUrostomBagSizeServices _urostomBagSize;

        public UrostomBagSizeController(IUrostomBagSizeServices urostomBagSize)
        {
            _urostomBagSize = urostomBagSize;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<UrostomBagSize> urostomBagSizeList = _urostomBagSize.GetAll().ToPagedList(page ?? 1, 10);
            return View(urostomBagSizeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UrostomBagSize obj)
        {
            if (ModelState.IsValid)
            {
                _urostomBagSize.Add(obj);
                TempData["Success"] = "سایز کیسه یورستومی با موفقیت ایجاد شد";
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
            var UrostomBagSizeFromDbFirst = _urostomBagSize.GetFirstOrDefault(b => b.Id == id);
            if (UrostomBagSizeFromDbFirst == null)
            {

                return NotFound();
            }

            return View(UrostomBagSizeFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(UrostomBagSize obj)
        {
            if (ModelState.IsValid)
            {
                _urostomBagSize.Update(obj);
                TempData["Success"] = "سایز کیسه یورستومی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _urostomBagSize.GetFirstOrDefault(x => x.Id == id);
            _urostomBagSize.Remove(obj);
            TempData["Success"] = "سایز کیسه یورستومی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

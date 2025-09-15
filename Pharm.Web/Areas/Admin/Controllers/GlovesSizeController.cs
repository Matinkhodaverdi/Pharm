using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GlovesSizeController : Controller
    {
        private readonly IGlovesSizeServices _glovesSizeServices;

        public GlovesSizeController(IGlovesSizeServices glovesSizeServices)
        {
            _glovesSizeServices = glovesSizeServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<GlovesSize> glovesSizeList = _glovesSizeServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(glovesSizeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(GlovesSize obj)
        {
            if (ModelState.IsValid)
            {
                _glovesSizeServices.Add(obj);
                TempData["Success"] = "سایز دستکش جراحی با موفقیت ایجاد شد";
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
            var GlovesSizeFromDbFirst = _glovesSizeServices.GetFirstOrDefault(b => b.Id == id);
            if (GlovesSizeFromDbFirst == null)
            {

                return NotFound();
            }

            return View(GlovesSizeFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(GlovesSize obj)
        {
            if (ModelState.IsValid)
            {
                _glovesSizeServices.Update(obj);
                TempData["Success"] = "سایز دستکش جراحی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _glovesSizeServices.GetFirstOrDefault(x => x.Id == id);
            _glovesSizeServices.Remove(obj);
            TempData["Success"] = "سایز دستکش جراحی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

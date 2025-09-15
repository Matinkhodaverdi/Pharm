using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ColorController : Controller
    {
        private readonly IColorServices _colorServices;

        public ColorController(IColorServices colorServices)
        {
            _colorServices = colorServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<Color> colorList = _colorServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(colorList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Color obj)
        {
            if (ModelState.IsValid)
            {
                _colorServices.Add(obj);
                TempData["Success"] = "دسته بندی رنگ با موفقیت ایجاد شد";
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
            var ColorFromDbFirst = _colorServices.GetFirstOrDefault(b => b.Id == id);
            if (ColorFromDbFirst == null)
            {

                return NotFound();
            }

            return View(ColorFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(Color obj)
        {
            if (ModelState.IsValid)
            {
                _colorServices.Update(obj);
                TempData["Success"] = "دسته بندی رنگ با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _colorServices.GetFirstOrDefault(x => x.Id == id);
            _colorServices.Remove(obj);
            TempData["Success"] = "دسته بندی رنگ با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

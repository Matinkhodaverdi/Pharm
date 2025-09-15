using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AbslangTypeController : Controller
    {
        private readonly IAbslangTypeServices _abslangTypeServices;

        public AbslangTypeController(IAbslangTypeServices abslangTypeServices)
        {
            _abslangTypeServices = abslangTypeServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<AbslangType> abslangTypeList = _abslangTypeServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(abslangTypeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AbslangType obj)
        {
            if (ModelState.IsValid)
            {
                _abslangTypeServices.Add(obj);
                TempData["Success"] = "نوع آبسلانگ با موفقیت ایجاد شد";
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
            var AbslangTypeFromDbFirst = _abslangTypeServices.GetFirstOrDefault(b => b.Id == id);
            if (AbslangTypeFromDbFirst == null)
            {

                return NotFound();
            }

            return View(AbslangTypeFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(AbslangType obj)
        {
            if (ModelState.IsValid)
            {
                _abslangTypeServices.Update(obj);
                TempData["Success"] = "نوع آبسلانگ با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _abslangTypeServices.GetFirstOrDefault(x => x.Id == id);
            _abslangTypeServices.Remove(obj);
            TempData["Success"] = "نوع آبسلانگ با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

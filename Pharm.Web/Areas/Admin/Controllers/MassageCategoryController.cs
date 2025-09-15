using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MassageCategoryController : Controller
    {
        private readonly IMassageCategoryServices _massageCategoryServices;

        public MassageCategoryController(IMassageCategoryServices massageCategoryServices)
        {
            _massageCategoryServices = massageCategoryServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<MassageCategory> massageCategoryList = _massageCategoryServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(massageCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(MassageCategory obj)
        {
            if (ModelState.IsValid)
            {
                _massageCategoryServices.Add(obj);
                TempData["Success"] = "دسته بندی ماساژور با موفقیت ایجاد شد";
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
            var MassageCategoryFromDbFirst = _massageCategoryServices.GetFirstOrDefault(b => b.Id == id);
            if (MassageCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(MassageCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(MassageCategory obj)
        {
            if (ModelState.IsValid)
            {
                _massageCategoryServices.Update(obj);
                TempData["Success"] = "دسته بندی ماساژور با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _massageCategoryServices.GetFirstOrDefault(x => x.Id == id);
            _massageCategoryServices.Remove(obj);
            TempData["Success"] = "دسته بندی ماساژور با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}
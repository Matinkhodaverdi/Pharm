using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UrostomBagCategoryController : Controller
    {
        private readonly IUrostomBagCategoryServices _urostomBagServices;

        public UrostomBagCategoryController(IUrostomBagCategoryServices urostomBagServices)
        {
            _urostomBagServices = urostomBagServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<UrostomBagCategory> urostomBagCategoryList = _urostomBagServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(urostomBagCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UrostomBagCategory obj)
        {
            if (ModelState.IsValid)
            {
                _urostomBagServices.Add(obj);
                TempData["Success"] = "دسته بندی کیسه یورستومی با موفقیت ایجاد شد";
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
            var UrostomBagCategoryFromDbFirst = _urostomBagServices.GetFirstOrDefault(b => b.Id == id);
            if (UrostomBagCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(UrostomBagCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(UrostomBagCategory obj)
        {
            if (ModelState.IsValid)
            {
                _urostomBagServices.Update(obj);
                TempData["Success"] = "دسته بندی کیسه یورستومی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _urostomBagServices.GetFirstOrDefault(x => x.Id == id);
            _urostomBagServices.Remove(obj);
            TempData["Success"] = "دسته بندی کیسه یورستومی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

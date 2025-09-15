using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TypeCategoryController : Controller
    {
        private readonly ITypeCategoryServices _typeCategory;

        public TypeCategoryController(ITypeCategoryServices typeCategory)
        {
            _typeCategory = typeCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<TypeCategory> typeCategoryList = _typeCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(typeCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TypeCategory obj)
        {
            if (ModelState.IsValid)
            {
                _typeCategory.Add(obj);
                TempData["Success"] = "نوع ضدعفونی کننده با موفقیت ایجاد شد";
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
            var TypeCategoryFromDbFirst = _typeCategory.GetFirstOrDefault(b => b.Id == id);
            if (TypeCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(TypeCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(TypeCategory obj)
        {
            if (ModelState.IsValid)
            {
                _typeCategory.Update(obj);
                TempData["Success"] = "نوع ضدعفونی کننده با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _typeCategory.GetFirstOrDefault(x => x.Id == id);
            _typeCategory.Remove(obj);
            TempData["Success"] = "نوع ضدعفونی کننده با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

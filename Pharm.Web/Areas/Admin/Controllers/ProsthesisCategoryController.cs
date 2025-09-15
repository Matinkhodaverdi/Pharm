using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProsthesisCategoryController : Controller
    {
        private readonly IProsthesisCategoryServices _prosthesisCategory;

        public ProsthesisCategoryController(IProsthesisCategoryServices prosthesisCategory)
        {
           _prosthesisCategory = prosthesisCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<ProsthesisCategory> prosthesisCategoryList =_prosthesisCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(prosthesisCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProsthesisCategory obj)
        {
            if (ModelState.IsValid)
            {
               _prosthesisCategory.Add(obj);
                TempData["Success"] = "دسته بندی پروتز سینه با موفقیت ایجاد شد";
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
            var ProsthesisCategoryFromDbFirst =_prosthesisCategory.GetFirstOrDefault(b => b.Id == id);
            if (ProsthesisCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(ProsthesisCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(ProsthesisCategory obj)
        {
            if (ModelState.IsValid)
            {
               _prosthesisCategory.Update(obj);
                TempData["Success"] = "دسته بندی پروتز سینه با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj =_prosthesisCategory.GetFirstOrDefault(x => x.Id == id);
           _prosthesisCategory.Remove(obj);
            TempData["Success"] = "دسته بندی پروتز سینه با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

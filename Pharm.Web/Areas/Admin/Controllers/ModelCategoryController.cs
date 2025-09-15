using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ModelCategoryController : Controller
    {
        private readonly IModelCategoryServices _modelCategory;

        public ModelCategoryController(IModelCategoryServices modelCategory)
        {
            _modelCategory = modelCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<ModelCategory> modelCategoryList = _modelCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(modelCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ModelCategory obj)
        {
            if (ModelState.IsValid)
            {
                _modelCategory.Add(obj);
                TempData["Success"] = "دسته بندی مدل با موفقیت ایجاد شد";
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
            var ModelCategoryFromDbFirst = _modelCategory.GetFirstOrDefault(b => b.Id == id);
            if (ModelCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(ModelCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(ModelCategory obj)
        {
            if (ModelState.IsValid)
            {
                _modelCategory.Update(obj);
                TempData["Success"] = "دسته بندی مدل با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _modelCategory.GetFirstOrDefault(x => x.Id == id);
            _modelCategory.Remove(obj);
            TempData["Success"] = "دسته بندی مدل با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

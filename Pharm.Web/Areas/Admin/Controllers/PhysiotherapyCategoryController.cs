using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhysiotherapyCategoryController : Controller
    {
        private readonly IPhysiotherapyCategoryServices _physiotherapyCategory;

        public PhysiotherapyCategoryController(IPhysiotherapyCategoryServices physiotherapyCategory)
        {
            _physiotherapyCategory = physiotherapyCategory;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<PhysiotherapyCategory> physiotherapyCategoryList = _physiotherapyCategory.GetAll().ToPagedList(page ?? 1, 10);
            return View(physiotherapyCategoryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(PhysiotherapyCategory obj)
        {
            if (ModelState.IsValid)
            {
                _physiotherapyCategory.Add(obj);
                TempData["Success"] = "دسته بندی فیزیوتراپی با موفقیت ایجاد شد";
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
            var PhysiotherapyCategoryFromDbFirst = _physiotherapyCategory.GetFirstOrDefault(b => b.Id == id);
            if (PhysiotherapyCategoryFromDbFirst == null)
            {

                return NotFound();
            }

            return View(PhysiotherapyCategoryFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(PhysiotherapyCategory obj)
        {
            if (ModelState.IsValid)
            {
                _physiotherapyCategory.Update(obj);
                TempData["Success"] = "دسته بندی فیزیوتراپی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _physiotherapyCategory.GetFirstOrDefault(x => x.Id == id);
            _physiotherapyCategory.Remove(obj);
            TempData["Success"] = "دسته بندی فیزیوتراپی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

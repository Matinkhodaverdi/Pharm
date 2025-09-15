using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EpiduralNeedleSizeController : Controller
    {
        private readonly IEpiduralNeedleSizeServices _epiduralNeedleSize;

        public EpiduralNeedleSizeController(IEpiduralNeedleSizeServices epiduralNeedleSize)
        {
            _epiduralNeedleSize = epiduralNeedleSize;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<EpiduralNeedleSize> epiduralNeedleSizeList = _epiduralNeedleSize.GetAll().ToPagedList(page ?? 1, 10);
            return View(epiduralNeedleSizeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EpiduralNeedleSize obj)
        {
            if (ModelState.IsValid)
            {
                _epiduralNeedleSize.Add(obj);
                TempData["Success"] = "دسته بندی سایز سوزن اپیدورال با موفقیت ایجاد شد";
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
            var EpiduralNeedleSizeFromDbFirst = _epiduralNeedleSize.GetFirstOrDefault(b => b.Id == id);
            if (EpiduralNeedleSizeFromDbFirst == null)
            {

                return NotFound();
            }

            return View(EpiduralNeedleSizeFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(EpiduralNeedleSize obj)
        {
            if (ModelState.IsValid)
            {
                _epiduralNeedleSize.Update(obj);
                TempData["Success"] = "دسته بندی سایز سوزن اپیدورال با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _epiduralNeedleSize.GetFirstOrDefault(x => x.Id == id);
            _epiduralNeedleSize.Remove(obj);
            TempData["Success"] = "دسته بندی سایز سوزن اپیدورال با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

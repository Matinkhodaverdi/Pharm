using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AroundTheChestController : Controller
    {
        private readonly IAroundTheChestServices _aroundTheChestServices;

        public AroundTheChestController(IAroundTheChestServices aroundTheChestServices)
        {
            _aroundTheChestServices = aroundTheChestServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<AroundTheChest> aroundTheChestList = _aroundTheChestServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(aroundTheChestList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AroundTheChest obj)
        {
            if (ModelState.IsValid)
            {
                _aroundTheChestServices.Add(obj);
                TempData["Success"] = "دسته بندی دور زیر سینه با موفقیت ایجاد شد";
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
            var AroundTheChestFromDbFirst = _aroundTheChestServices.GetFirstOrDefault(b => b.Id == id);
            if (AroundTheChestFromDbFirst == null)
            {

                return NotFound();
            }

            return View(AroundTheChestFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(AroundTheChest obj)
        {
            if (ModelState.IsValid)
            {
                _aroundTheChestServices.Update(obj);
                TempData["Success"] = "دسته بندی دور زیر سینه با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _aroundTheChestServices.GetFirstOrDefault(x => x.Id == id);
            _aroundTheChestServices.Remove(obj);
            TempData["Success"] = "دسته بندی دور زیر سینه با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleServices _roleServices;

        public RoleController(IRoleServices roleServices)
        {
            _roleServices = roleServices;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<Role> RoleList = _roleServices.GetAll().ToPagedList(page ?? 1, 10);
            return View(RoleList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Role obj)
        {
            if (ModelState.IsValid)
            {
                _roleServices.Add(obj);
                TempData["Success"] = "نقش با موفقیت ایجاد شد";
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
            var RoleFromDbFirst = _roleServices.GetFirstOrDefault(b => b.Id == id);
            if (RoleFromDbFirst == null)
            {

                return NotFound();
            }

            return View(RoleFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(Role obj)
        {
            if (ModelState.IsValid)
            {
                _roleServices.Update(obj);
                TempData["Success"] = "نقش با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _roleServices.GetFirstOrDefault(x => x.Id == id);
            _roleServices.Remove(obj);
            TempData["Success"] = "نقش با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

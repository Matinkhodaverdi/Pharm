using Microsoft.AspNetCore.Mvc;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PaperChannelController : Controller
    {
        private readonly IPaperChannelServices _paperChannel;

        public PaperChannelController(IPaperChannelServices paperChannel)
        {
            _paperChannel = paperChannel;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<PaperChannel> paperChannelList = _paperChannel.GetAll().ToPagedList(page ?? 1, 10);
            return View(paperChannelList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(PaperChannel obj)
        {
            if (ModelState.IsValid)
            {
                _paperChannel.Add(obj);
                TempData["Success"] = "کانال نوار کاغذی با موفقیت ایجاد شد";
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
            var PaperChannelFromDbFirst = _paperChannel.GetFirstOrDefault(b => b.Id == id);
            if (PaperChannelFromDbFirst == null)
            {

                return NotFound();
            }

            return View(PaperChannelFromDbFirst);
        }

        [HttpPost]
        public IActionResult Edit(PaperChannel obj)
        {
            if (ModelState.IsValid)
            {
                _paperChannel.Update(obj);
                TempData["Success"] = "کانال نوار کاغذی با موفقیت ویرایش شد";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _paperChannel.GetFirstOrDefault(x => x.Id == id);
            _paperChannel.Remove(obj);
            TempData["Success"] = "کانال نوار کاغذی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

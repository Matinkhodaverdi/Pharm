using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using X.PagedList;

namespace Pharm.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PaperDimensionController : Controller
    {
        private readonly IPaperDimensionServices _paperDimension;
        private readonly IPaperChannelServices _paperChannel;

        public PaperDimensionController(IPaperDimensionServices paperDimension,IPaperChannelServices paperChannel)
        {
            _paperDimension = paperDimension;
            _paperChannel = paperChannel;
        }
        public IActionResult Index(int? page)
        {
            IEnumerable<PaperDimension> paperDimensionList = _paperDimension.GetAll().ToPagedList(page ?? 1, 10);
            return View(paperDimensionList);
        }

        public IActionResult Create()
        {
            PaperDimensionVM paperDimensionVM = new PaperDimensionVM()
            {
                PaperDimension = new(),
                PaperChannelList = _paperChannel.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })

            };
            return View(paperDimensionVM);
        }

        [HttpPost]
        public IActionResult Create(PaperDimensionVM obj)
        {
            if (ModelState.IsValid)
            {
                _paperDimension.Add(obj);
                TempData["Success"] = "ابعاد نوارکاغذی با موفقیت ایجاد شد";
                return RedirectToAction("Index");
            }

            return View(obj);
        }

        public IActionResult Edit(int? id)
        {
            PaperDimensionVM paperDimensionVM = new()
            {
                PaperDimension = new(),
                PaperChannelList = _paperChannel.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })

            };
            if (paperDimensionVM != null)
            {
                paperDimensionVM.PaperDimension = _paperDimension.GetFirstOrDefault(b => b.Id == id);
                return View(paperDimensionVM);
            }
            return View(paperDimensionVM);
        }

        [HttpPost]
        public IActionResult Edit(PaperDimensionVM obj)
        {
            if (ModelState.IsValid)
            {
                if(obj.PaperDimension.Id != null)
                {
                    _paperDimension.Update(obj.PaperDimension);
                    TempData["Success"] = "ابعاد نوارکاغذی با موفقیت ویرایش شد";
                    return RedirectToAction("Index");
                }
               
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            var obj = _paperDimension.GetFirstOrDefault(x => x.Id == id);
            _paperDimension.Remove(obj);
            TempData["Success"] = "ابعاد نوارکاغذی با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}

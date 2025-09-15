using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;

namespace Pharm.Models.ViewModels
{
    public class PaperDimensionVM
    {
        public PaperDimension PaperDimension { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> PaperChannelList { get; set; }

       
    }
}


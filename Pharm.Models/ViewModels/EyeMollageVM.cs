using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class EyeMollageVM
    {
        public EyeMollage EyeMollage { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> MollageList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

      
    }
}


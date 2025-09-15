using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class AbslangVM
    {
        public Abslang Abslang { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> AbslangTypeList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryCategoryList { get; set; }
    }
}


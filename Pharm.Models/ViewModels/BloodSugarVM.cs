using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class BloodSugarVM
    {
        public BloodSugar BloodSugar { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BloodSugarCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}


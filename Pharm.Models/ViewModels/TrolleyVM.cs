using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class TrolleyVM
    {
        public Trolley Trolley { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> ModelCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> SizeCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> TrolleyCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}


using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class SurgicalBraVM
    {
        public SurgicalBra SurgicalBra { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> SurgicalBraCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> ColorList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> SizeList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> AroundTheChestList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}


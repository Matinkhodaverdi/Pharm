using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class UrostomBagVM
    {
        public UrostomBag UrostomBag { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> UrostomBagCategoryList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> ColorList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> UrostomBagSizeList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}


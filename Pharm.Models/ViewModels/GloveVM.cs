using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;

namespace Pharm.Models.ViewModels
{
    public class GloveVM
    {
        public Glove Glove { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> GlovesSizeList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}


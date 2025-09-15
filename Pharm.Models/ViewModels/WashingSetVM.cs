using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels
{
    public class WashingSetVM
    {
        public WashingSet WashingSet { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> NumberCategoryList {  get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryCategoryList { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class Bed:BaseEntity
    {
        [Display(Name ="نام تخت")]
        [Required(ErrorMessage ="وارد کردن نام تخت اجباریست")]
        public string Name { get; set; }

        [Display(Name = "ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست")]
        public string Ability { get; set; }

        [Display(Name = "انتخاب تخت")]
        [Required(ErrorMessage = "انتخاب تخت اجباریست")]
        public int BedCategoryId { get; set; }

        [ForeignKey("BedCategoryId")]
        [ValidateNever]
        public BedCategory BedCategory { get; set; }
    }
}

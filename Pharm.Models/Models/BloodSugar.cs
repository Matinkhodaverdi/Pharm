using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class BloodSugar:BaseEntity
    {
       
        [Required(ErrorMessage = "وارد کردن نام قند سنج اجباریست")]
        [Display(Name = "نام قند سنج")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن مشخصات سوزن اجباریست")]
        [Display(Name = " مشخصات سوزن")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Specs { get; set; }
        
        [Required(ErrorMessage = "انتخاب کردن دسته بندی قند سنج اجباریست")]
        [Display(Name = "انتخاب دسته بندی قند سنج")]
        public int BloodSugarCategoryId { get; set; }

        [ForeignKey("BloodSugarCategoryId")]
        [ValidateNever]
        public BloodSugarCategory BloodSugarCategory { get; set; }

    }
}



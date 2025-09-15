using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class OxygenGenerator:BaseEntity
    {
        

        [Required(ErrorMessage = "وارد کردن نام اکسیژن ساز اجباریست")]
        [Display(Name = "نام اکسیژن ساز")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن سال گارانتی اجباریست")]
        [Display(Name = "سال گارانتی")]
        public string Warranty { get; set; }


        [Required(ErrorMessage = "انتخاب کردن دسته بندی اکسیژن ساز اجباریست")]
        [Display(Name = "انتخاب دسته بندی اکسیژن ساز")]
        public int OxygenGeneratorCategoryId { get; set; }

        [ForeignKey("OxygenGeneratorCategoryId")]
        [ValidateNever]
        public OxygenGeneratorCategory OxygenGeneratorCategory { get; set; }

    }
}



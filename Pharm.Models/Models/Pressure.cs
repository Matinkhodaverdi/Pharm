using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Pressure:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام فشارسنج اجباریست")]
        [Display(Name = "نام فشارسنج")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        
        [Display(Name = "سخن گو")]
        public  bool Speaker { get; set; }

        [Display(Name = "حافظه ذخیره")]
        public bool Memory { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دسته بندی فشارسنج اجباریست")]
        [Display(Name = "انتخاب دسته بندی فشارسنج")]
        public int PressureCategoryId { get; set; }

        [ForeignKey("PressureCategoryId")]
        [ValidateNever]
        public PressureCategory PressureCategory { get; set; }

    }
}
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Fumigation:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام دستگاه بخور اجباریست")]
        [Display(Name = "نام دستگاه بخور")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

       
        [Display(Name = "تایمر")]
        public TimerEnum Timer { get; set; }


        [Required(ErrorMessage = "وارد کردن مدت زمان کارکرد اجباریست")]
        [Display(Name = "مدت زمان کارکرد")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Time { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دسته بندی دستگاه بخور اجباریست")]
        [Display(Name = "انتخاب دسته بندی دستگاه بخور")]
        public int FumigationCategoryId { get; set; }

        [ForeignKey("FumigationCategoryId")]
        [ValidateNever]
        public FumigationCategory FumigationCategory { get; set; }

    }
}

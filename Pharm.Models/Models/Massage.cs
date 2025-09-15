using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Massage:BaseEntity
    {
        
        [Required(ErrorMessage = "وارد کردن نام ماساژور اجباریست")]
        [Display(Name = "نام ماساژور")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "کنترل از راه دور ")]
        public TimerEnum Control { get; set; }


        [Required(ErrorMessage = "انتخاب کردن دسته بندی  ماساژور اجباریست")]
        [Display(Name = "انتخاب دسته بندی  ماساژور")]
        public int MassageCategoryId { get; set; }

        [ForeignKey("MassageCategoryId")]
        [ValidateNever]
        public MassageCategory MassageCategory { get; set; }

    }
}

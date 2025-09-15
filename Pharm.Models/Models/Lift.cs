using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Lift:BaseEntity
    {
       
        [Required(ErrorMessage = "وارد کردن نام بالابر اجباریست")]
        [Display(Name = "نام بالابر")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن تحمل وزن اجباریست")]
        [Display(Name = "تحمل وزن")]
        public string MaxWeigth { get; set; }

        [Required(ErrorMessage = "وارد کردن وزن بالابر اجباریست")]
        [Display(Name = "وزن بالابر")]
        public string Weigth { get; set; }


        [Display(Name = "کنترل از راه دور ")]
        public TimerEnum Control { get; set; }


        [Required(ErrorMessage = "انتخاب کردن دسته بندی بالابر اجباریست")]
        [Display(Name = "انتخاب دسته بندی بالابر")]
        public int LiftCategoryId { get; set; }

        [ForeignKey("LiftCategoryId")]
        [ValidateNever]
        public LiftCategory LiftCategory { get; set; }

    }
}


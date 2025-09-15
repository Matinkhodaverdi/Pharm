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
    public class SlimmingBelt:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام کمربند اجباریست")]
        [Display(Name = "نام کمربند")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }


        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }


        [Display(Name = "انتخاب کمربند لاغری")]
        [Required(ErrorMessage = "انتخاب کمربند لاغری اجباریست.")]
        public int SlimmingBeltCategoryId { get; set; }

        [ForeignKey("SlimmingBeltCategoryId")]
        [ValidateNever]
        public SlimmingBeltCategory SlimmingBeltCategory { get; set; }
    }
}

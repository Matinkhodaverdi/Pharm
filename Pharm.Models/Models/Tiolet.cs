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
    public class Tiolet:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام توالت فرنگی اجباریست")]
        [Display(Name = "نام توالت فرنگی")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = " قابلیت")]
        [Required(ErrorMessage = "وارد کردن قابلیت توالت فرنگی اجباریست.")]
        public string Ability { get; set; }

        [Required(ErrorMessage = "وارد کردن تحمل وزن اجباریست")]
        [Display(Name = "تحمل وزن")]
        public string Weight { get; set; }

        [Display(Name = "توالت فرنگی ")]
        public int TioletCategoryId { get; set; }

        [ForeignKey("TioletCategoryId")]
        [ValidateNever]
        public TioletCategory TioletCategory { get; set; }
    }
}

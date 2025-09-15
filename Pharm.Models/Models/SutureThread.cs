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
    public class SutureThread:BaseEntity
    {
        [Display(Name = "نام محصول")]
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        public string Name { get; set; }

        [Display(Name = "ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست")]
        public string Ability { get; set; }

        [Display(Name = "جنس")]
        [Required(ErrorMessage = "وارد کردن جنس محصول اجباریست")]
        public string Gender { get; set; }

        [Display(Name = "رنگ")]
        [Required(ErrorMessage = "وارد کردن رنگ محصول اجباریست")]
        public int ColorId { get; set; }

        [ForeignKey("ColorId")]
        [ValidateNever]
        public Color Color { get; set; }
    }
}

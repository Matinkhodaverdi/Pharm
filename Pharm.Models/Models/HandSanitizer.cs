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
    public class HandSanitizer:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن حجم اجباریست")]
        [Display(Name = " حجم ")]
        public string Volume { get; set; }

        [Required(ErrorMessage = "وارد کردن نوع ضدعفونی کننده اجباریست")]
        [Display(Name = " نوع ضدعفونی کننده ")]
        public int TypeCategoryId { get; set; }

        [ForeignKey("TypeCategoryId")]
        [ValidateNever]
        public TypeCategory TypeCategory { get; set; }

        [Required(ErrorMessage = "وارد کردن مناسب برای اجباریست")]
        [Display(Name = "مناسب برای")]
        public string SuitableFor { get; set; }
    }
}

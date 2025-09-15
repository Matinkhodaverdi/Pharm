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
    public class Latex:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن تعداد در بسته اجباریست")]
        [Display(Name = "تعداد در بسته")]
        public string Number { get; set; }

        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دستکش لاتکس اجباریست")]
        [Display(Name = "انتخاب دستکش لاتکس ")]
        public int LatexCategoryId { get; set; }

        [ForeignKey("LatexCategoryId")]
        [ValidateNever]
        public LatexCategory LatexCategory { get; set; }

        [Required(ErrorMessage = "انتخاب کردن سایز دستکش اجباریست")]
        [Display(Name = "انتخاب سایز دستکش")]
        public int SizeCategoryId { get; set; }

        [ForeignKey("SizeCategoryId")]
        [ValidateNever]
        public SizeCategory SizeCategory { get; set; }
    }
}

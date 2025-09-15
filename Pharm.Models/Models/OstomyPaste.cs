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
    public class OstomyPaste:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }


        [Required(ErrorMessage = "وارد کردن وزن اجباریست")]
        [Display(Name = "وزن")]
        public string Weigth { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دسته بندی خمیر استومی اجباریست")]
        [Display(Name = "انتخاب دسته بندی خمیر استومی ")]
        public int OstomyPasteCategoryId { get; set; }

        [ForeignKey("OstomyPasteCategoryId")]
        [ValidateNever]
        public OstomyPasteCategory OstomyPasteCategory { get; set; }
    }
}

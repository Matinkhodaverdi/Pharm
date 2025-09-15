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
    public class OstomyPowder:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن تعداد محصول اجباریست")]
        [Display(Name = "تعداد محصول")]
        public string Number { get; set; }


        [Required(ErrorMessage = "انتخاب کردن  سایز کیسه یورستومی اجباریست")]
        [Display(Name = "انتخاب سایز کیسه یورستومی")]
        public int OstomyPowderSizeId { get; set; }

        [ForeignKey("OstomyPowderSizeId")]
        [ValidateNever]
        public OstomyPowderSize OstomyPowderSize { get; set; }

    }
}

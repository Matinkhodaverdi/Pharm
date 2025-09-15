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
    public class WashingSet:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن راهنمای استفاده از پیپت شستشو اجباریست")]
        [Display(Name = "راهنمای استفاده از پیپت شستشو")]
        [MaxLength(1000, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        [DataType(DataType.Text)]
        public string Guide { get; set; }

        [Required(ErrorMessage = "وارد کردن تعداد در بسته اجباریست")]
        [Display(Name = "تعداد در بسته")]
        public int NumberCategoryId { get; set; }

        [ForeignKey("NumberCategoryId")]
        [ValidateNever]
        public NumberCategory NumberCategory { get; set; }
    }
}

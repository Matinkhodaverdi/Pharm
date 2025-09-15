using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class MedicalInstrument:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "افشانه")]
        public TimerEnum Afshana { get; set; }

        [Display(Name = "نیاز به رقیق شدن")]
        public TimerEnum Diluted { get; set; }

        [Display(Name = "نرم کننده")]
        public TimerEnum Emollient { get; set; }

        [Display(Name = "الکل")]
        public TimerEnum Alcohol { get; set; }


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

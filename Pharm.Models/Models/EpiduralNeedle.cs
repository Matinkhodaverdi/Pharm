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
    public class EpiduralNeedle:BaseEntity
    {

        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }

        [Required(ErrorMessage = "انتخاب کردن سایز سوزن اپیدورال اجباریست")]
        [Display(Name = "انتخاب سوزن سوزن اپیدورال")]
        public int EpiduralNeedleSizeId { get; set; }

        [ForeignKey("EpiduralNeedleSizeId")]
        [ValidateNever]
        public EpiduralNeedleSize EpiduralNeedleSize { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;


namespace Pharm.Models.Models
{
    public class Scale:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام ترازو اجباریست")]
        [Display(Name = "نام ترازو")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن تحمل وزن اجباریست")]
        [Display(Name = "تحمل وزن")]
        public string Weight { get; set; }

        [Required(ErrorMessage = "وارد کردن جنس بدنه اجباریست")]
        [Display(Name = "جنس بدنه")]
        public GenderEnum Gender { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دسته بندی ترازو اجباریست")]
        [Display(Name = "انتخاب دسته بندی ترازو")]
        public int ScaleCategoryId { get; set; }

        [ForeignKey("ScaleCategoryId")]
        [ValidateNever]
        public ScaleCategory ScaleCategory { get; set; }

    }

    
}


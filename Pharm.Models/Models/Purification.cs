using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Purification:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام تصفیه هوا اجباریست")]
        [Display(Name = "نام تصفیه هوا")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن جنس بدنه اجباریست")]
        [Display(Name = "جنس بدنه")]     
        public GenderEnum Gender { get; set; }

        [Required(ErrorMessage = "وارد کردن وزن دستگاه اجباریست")]
        [Display(Name = "وزن دستگاه")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Weight { get; set; }


        [Required(ErrorMessage = "انتخاب کردن دسته بندی تصفیه هوا اجباریست")]
        [Display(Name = "انتخاب دسته بندی تصفیه هوا")]
        public int PurificationCategoryId { get; set; }

        [ForeignKey("PurificationCategoryId")]
        [ValidateNever]
        public PurificationCategory PurificationCategory { get; set; }

    }

   
}


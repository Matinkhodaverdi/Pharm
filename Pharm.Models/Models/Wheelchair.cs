using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Wheelchair:BaseEntity
    {
        

        [Required(ErrorMessage = "وارد کردن نام ویلچر اجباریست")]
        [Display(Name = "نام ویلچر")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "جاپایی")]
        public string Leg { get; set; }


        [Display(Name = "تحمل وزن ")]
        public string MaxWeight { get; set; }

        [Display(Name = "وزن ویلچر")]
        public string Weight { get; set; }

        [Required(ErrorMessage = "انتخاب کردن دسته بندی ویلچر اجباریست")]
        [Display(Name = "انتخاب دسته بندی ویلچر")]
        public int CategoryWheelchairId { get; set; }

        [ForeignKey("CategoryWheelchairId")]
        [ValidateNever]
        public WheelchairCategory CategoryWheelchair { get; set; }

    }
}



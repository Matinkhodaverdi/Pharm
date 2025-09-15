using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Optometry:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام بینایی سنجی اجباریست")]
        [Display(Name = "نام  بینایی سنجی")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن ضخامت اجباریست")]
        [Display(Name = "ضخامت")]
        public string width { get; set; }

        [Required(ErrorMessage = "وارد کردن صفحه نمایش اجباریست")]
        [Display(Name = "صفحه نمایش")]
        public string Screen { get; set; }


        [Required(ErrorMessage = "انتخاب کردن دسته بندی  بینایی سنجی اجباریست")]
        [Display(Name = "انتخاب دسته بندی  بینایی سنجی")]
        public int OptometryCategoryId { get; set; }

        [ForeignKey("OptometryCategoryId")]
        [ValidateNever]
        public OptometryCategory OptometryCategory { get; set; }

    }
}

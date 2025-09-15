using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharm.Models.Models
{
    public class Thermometer:BaseEntity
    {
        

        [Required(ErrorMessage = "وارد کردن نام تب سنج اجباریست")]
        [Display(Name = "نام تب سنج")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن دقت اجباریست")]
        [Display(Name = "دقت")]
        public double Precision { get; set; }
        
        [Required(ErrorMessage = "وارد کردن دامنه اندازه گیری اجباریست")]
        [Display(Name = "دامنه اندازه گیری")]
        public string Domain { get; set; }

 
        [Required(ErrorMessage = "انتخاب کردن دسته بندی تب سنج اجباریست")]
        [Display(Name = "انتخاب دسته بندی تب سنج")]
        public int ThermometerCategoryId { get; set; }

        [ForeignKey("ThermometerCategoryId")]
        [ValidateNever]
        public ThermometerCategory ThermometerCategory { get; set; }

    }
}


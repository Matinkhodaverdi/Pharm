using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Diagnostics.Metrics;
using Pharm.Models.Models.Category;

namespace Pharm.Models.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن توضیحات اجباریست")]
        [Display(Name = "توضیحات")]
        [MaxLength(2000, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        [DataType(DataType.Text)]
        public string Description { get; set; }

        [Required(ErrorMessage = "وارد کردن تصویر اجباریست")]
        [Display(Name = "تصویر ")]
        [ValidateNever]
        public string Image { get; set; }

        [Required(ErrorMessage = "وارد کردن قیمت اجباریست")]
        [Display(Name = "قیمت")]
        public double Price { get; set; }

        [Required(ErrorMessage = "انتخاب کردن کشور ساخت اجباریست")]
        [Display(Name = "کشور ساخت")]
        public int CountryCategoryId { get; set; }

        [ForeignKey("CountryCategoryId")]
        [ValidateNever]
        public CountryCategory CountryCategory { get; set; }

        [Required(ErrorMessage = "انتخاب کردن برند اجباریست")]
        [Display(Name = "انتخاب برند")]
        public int BrandId { get; set; }

        [ForeignKey("BrandId")]
        [ValidateNever]
        public Brand Brand { get; set; }
    }
}
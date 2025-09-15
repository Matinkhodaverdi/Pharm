using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class MuscleMollage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن توضیحات اجباریست")]
        [Display(Name = "توضیحات")]
        [MaxLength(3000, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        [DataType(DataType.Text)]
        public string Description { get; set; }

        [Required(ErrorMessage = "وارد کردن تصویر اجباریست")]
        [Display(Name = "تصویر ")]
        [ValidateNever]
        public string Image { get; set; }

        [Required(ErrorMessage = "انتخاب کردن برند اجباریست")]
        [Display(Name = "انتخاب برند")]
        public int BrandId { get; set; }

        [ForeignKey("BrandId")]
        [ValidateNever]
        public Brand Brand { get; set; }

        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }

        [Required(ErrorMessage = "انتخاب کردن مولاژ اجباریست")]
        [Display(Name = "انتخاب مولاژ")]
        public int MollageCategoryId { get; set; }

        [ForeignKey("MollageCategoryId")]
        [ValidateNever]
        public MollageCategory MollageCategory { get; set; }

        [Required(ErrorMessage = "وارد کردن قیمت اجباریست")]
        [Display(Name = "قیمت")]
        public double Price { get; set; }

        [Display(Name = " راهنمای استفاده از مولاژ")]
        [Required(ErrorMessage = "وارد کردن راهنمای استفاده از مولاژ اجباریست.")]
        [MaxLength(3000, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Guide { get; set; }
    }
}

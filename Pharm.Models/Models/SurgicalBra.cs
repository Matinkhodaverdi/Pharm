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
    public class SurgicalBra:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام سوتین اجباریست")]
        [Display(Name = "نام سوتین ")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }
        [Display(Name = " دسته بندی سوتین")]
        [Required(ErrorMessage = "انتخاب دسته بندی سوتین اجباریست.")]
        public int SurgicalBraCategoryId { get; set; }


        [ForeignKey("SurgicalBraCategoryId")]
        [ValidateNever]
        public SurgicalBraCategory SurgicalBraCategory { get; set; }


        [Display(Name = " سایز")]
        [Required(ErrorMessage = "انتخاب سایز محصول اجباریست.")]
        public int SizeCategoryId { get; set; }


        [ForeignKey("SizeCategoryId")]
        [ValidateNever]
        public SizeCategory SizeCategory { get; set; }


        [Display(Name = " دور زیرسینه")]
        [Required(ErrorMessage = "انتخاب دور زیرسینه اجباریست.")]
        public int AroundTheChestId { get; set; }


        [ForeignKey("AroundTheChestId")]
        [ValidateNever]
        public AroundTheChest AroundTheChest { get; set; }


        [Display(Name = " رنگ")]
        [Required(ErrorMessage = "انتخاب رنگ محصول اجباریست.")]
        public int ColorId { get; set; }

        [ForeignKey("ColorId")]
        [ValidateNever]
        public Color Color { get; set; }


        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "انتخاب ویژگی محصول اجباریست.")]
        public string Ability { get; set; }
    }
}

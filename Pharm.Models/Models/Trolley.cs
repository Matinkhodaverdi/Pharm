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
    public class Trolley : BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام ترالی اجباریست")]
        [Display(Name = "نام ترالی")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }


        [Required(ErrorMessage = "انتخاب کردن مدل اجباریست")]
        [Display(Name = "انتخاب مدل")]
        public int ModelCategoryId { get; set; }

        [ForeignKey("ModelCategoryId")]
        [ValidateNever]
        public ModelCategory ModelCategory { get; set; }


        [Required(ErrorMessage = "انتخاب کردن سایز اجباریست")]
        [Display(Name = "انتخاب سایز")]
        public int SizeCategoryId { get; set; }

        [ForeignKey("SizeCategoryId")]
        [ValidateNever]
        public SizeCategory SizeCategory { get; set; }


        [Required(ErrorMessage = "انتخاب کردن ترالی اجباریست")]
        [Display(Name = "انتخاب ترالی")]
        public int TrolleyCategoryId { get; set; }

        [ForeignKey("TrolleyCategoryId")]
        [ValidateNever]
        public TrolleyCategory TrolleyCategory { get; set; }

    }
}

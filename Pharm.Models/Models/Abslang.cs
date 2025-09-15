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
    public class Abslang:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن طول آبسلانگ اجباریست")]
        [Display(Name = "طول آبسلانگ")]
        public string Length { get; set; }

        [Required(ErrorMessage = "وارد کردن عرض آبسلانگ اجباریست")]
        [Display(Name = "عرض آبسلانگ")]
        public string Width { get; set; }

        [Required(ErrorMessage = "انتخاب کردن کانال آبسلانگ اجباریست")]
        [Display(Name = "انتخاب کانال آبسلانگ")]
        public int AbslangTypeId { get; set; }

        [ForeignKey("AbslangTypeId")]
        [ValidateNever]
        public AbslangType AbslangType { get; set; }
    }
}

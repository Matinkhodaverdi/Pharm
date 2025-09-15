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
    public class ECGPaper:BaseEntity
    {
       

        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست")]
        [Display(Name = "ویژگی")]
        [MaxLength(1000, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        [DataType(DataType.Text)]
        public string Ability { get; set; }


        [Required(ErrorMessage = "انتخاب کردن کانال نوار کاغذی اجباریست")]
        [Display(Name = "انتخاب کانال نوار کاغذی")]
        public int PaperChannelId { get; set; }

        [ForeignKey("PaperChannelId")]
        [ValidateNever]
        public PaperChannel PaperChannel { get; set; }

        [Required(ErrorMessage = "وارد کردن طول نوار کاغذی اجباریست")]
        [Display(Name = "طول نوار کاغذی")]
        public string Length { get; set; }

        [Required(ErrorMessage = "وارد کردن عرض نوار کاغذی اجباریست")]
        [Display(Name = "عرض نوار کاغذی")]
        public string Width { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class NasalTampon:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن طول تامپون اجباریست")]
        [Display(Name = "طول تامپون")]
        public string Length { get; set; }

        [Required(ErrorMessage = "وارد کردن عرض تامپون اجباریست")]
        [Display(Name = "عرض تامپون")]
        public string Width { get; set; }

        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }

        [Display(Name = " جنس")]
        [Required(ErrorMessage = "وارد کردن جنس محصول اجباریست.")]
        public string Gender { get; set; }
    }
}

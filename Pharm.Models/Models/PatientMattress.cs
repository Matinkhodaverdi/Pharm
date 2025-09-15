using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class PatientMattress:BaseEntity
    {

        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = " ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست.")]
        public string Ability { get; set; }

        [Display(Name = " وزن")]
        [Required(ErrorMessage = "وارد کردن وزن محصول اجباریست.")]
        public string Weight { get; set; }

        [Display(Name = " ابعاد")]
        [Required(ErrorMessage = "وارد کردن ابعاد محصول اجباریست.")]
        public string Dimensions { get; set; }
    }
}
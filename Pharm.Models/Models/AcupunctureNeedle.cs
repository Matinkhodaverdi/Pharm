using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class AcupunctureNeedle:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام محصول اجباریست")]
        [Display(Name = "نام محصول")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن ضخامت سوزن اجباریست")]
        [Display(Name = "ضخامت سوزن")]
        public string Width { get; set; }

        [Required(ErrorMessage = "وارد کردن جنس سوزن اجباریست")]
        [Display(Name = "جنس سوزن")]
        public string Gender { get; set; }
    }
}

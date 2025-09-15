using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class MicroneedlingPen:BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام قلم")]
        [Required(ErrorMessage = "وارد کردن نام قلم اجباریست")]
        public string Name { get; set; }

        [Display(Name = "ویژگی")]
        [Required(ErrorMessage = "وارد کردن ویژگی محصول اجباریست")]
        public string Ability { get; set; }

    }
}

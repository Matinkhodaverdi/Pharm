using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class SlimmingBeltCategory
    {
        [Key]
        public int Id { get; set; }

        [Display(Name ="نام محصول")]
        [Required(ErrorMessage ="وارد کردن نام محصول اجباریست")]
        public string Name { get; set; }
    }
}

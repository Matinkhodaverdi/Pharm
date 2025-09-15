using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class GlovesSize
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن سایز دستکش جراحی اجباریست")]
        [Display(Name = "سایز دستکش جراحی")]
        public string Name { get; set; }
    }
}

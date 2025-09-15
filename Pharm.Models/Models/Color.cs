using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class Color
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن رنگ اجباریست")]
        [Display(Name = "رنگ")]
        public string Name { get; set; }
    }
}

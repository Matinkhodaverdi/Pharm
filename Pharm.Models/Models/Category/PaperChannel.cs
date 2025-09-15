using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class PaperChannel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن کانال نوار کاغذی اجباریست")]
        [Display(Name = "کانال نوار کاغذی")]
        public string Name { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class TypeCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نوع ضدعفونی کننده اجباریست")]
        [Display(Name = "نوع ضدعفونی کننده")]
        public string Name { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class AbslangType
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن انواع آبسلانگ اجباریست")]
        [Display(Name = "نوع آبسلانگ")]
        public string Name { get; set; }
    }
}
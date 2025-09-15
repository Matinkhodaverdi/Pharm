using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class SurgicalBraCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی سوتین اجباریست")]
        [Display(Name = "دسته بندی سوتین")]
        public string Name { get; set; }
    }
}

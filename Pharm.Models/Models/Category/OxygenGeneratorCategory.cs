using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class OxygenGeneratorCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی اکسیژن ساز اجباریست")]
        [Display(Name = "دسته بندی اکسیژن ساز")]
        public string Name { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class UrostomBagCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی کیسه یورستومی اجباریست")]
        [Display(Name = "دسته بندی کیسه یورستومی")]
        public string Name { get; set; }
    }
}

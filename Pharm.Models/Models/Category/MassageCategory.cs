using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class MassageCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام دسته بندی ماساژور اجباریست")]
        [Display(Name = "نام دسته بندی ماساژور")]
        public string Name { get; set; }


    }
}

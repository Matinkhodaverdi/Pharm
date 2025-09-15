using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class TioletCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی توالت فرنگی اجباریست")]
        [Display(Name = "دسته بندی توالت فرنگی")]
        public string Name { get; set; }
    }
}

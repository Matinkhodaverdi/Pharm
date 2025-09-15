using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class BedCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی تخت پزشکی اجباریست")]
        [Display(Name = "دسته بندی تخت پزشکی")]
        public string Name { get; set; }
    }
}

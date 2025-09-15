using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class PhysiotherapyCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی فیزیوتراپی اجباریست")]
        [Display(Name = "دسته بندی فیزیوتراپی")]
        public string Name { get; set; }
    }
}

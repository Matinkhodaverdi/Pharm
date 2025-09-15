using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class OstomyPasteCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی خمیر استومی اجباریست")]
        [Display(Name = "دسته بندی خمیر استومی")]
        public string Name { get; set; }
    }
}

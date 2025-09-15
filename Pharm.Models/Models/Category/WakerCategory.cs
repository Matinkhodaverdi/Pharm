using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class WakerCategory
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی واکر و عصا اجباریست")]
        [Display(Name = "دسته بندی واکر و عصا")]
        public string Name { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class AroundTheChest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دور زیر سینه اجباریست")]
        [Display(Name = "دور زیر سینه")]
        public string Name { get; set; }
    }
}

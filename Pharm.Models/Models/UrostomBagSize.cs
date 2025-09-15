using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class UrostomBagSize
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن دسته بندی سایز کیسه یورستومی اجباریست")]
        [Display(Name = "سایز کیسه یورستومی ")]
        [MaxLength(100, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }
    }
}

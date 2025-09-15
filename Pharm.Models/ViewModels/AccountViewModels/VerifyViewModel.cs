using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.AccountViewModels
{
    public class VerifyViewModel
    {
        [Required(ErrorMessage = "وارد کردن ایمیل اجباریست")]
        [EmailAddress]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

    }
}

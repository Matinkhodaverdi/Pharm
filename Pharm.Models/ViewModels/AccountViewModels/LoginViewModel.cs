using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {

        [Required(ErrorMessage = "وارد کردن ایمیل اجباریست")]
        [EmailAddress]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }


        [Required(ErrorMessage = "وارد کردن رمزعبور اجباریست")]
        [Display(Name = "رمزعبور ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "مرا به خاطر بسپار؟")]
        public bool ReMemberMe { get; set; }
    }
}

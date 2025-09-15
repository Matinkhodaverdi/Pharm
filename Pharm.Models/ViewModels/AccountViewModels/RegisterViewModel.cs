using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.AccountViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "وارد کردن نام اجباریست")]
        public string Name { get; set; }


        [Required(ErrorMessage = "وارد کردن ایمیل اجباریست")]
        [EmailAddress]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }


        [Required(ErrorMessage = "وارد کردن رمزعبور اجباریست")]
        [Display(Name = "رمزعبور ")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "تکرار رمز عبور با رمزعبور مطابقت ندارد")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        public string Password { get; set; }


        [Required(ErrorMessage = "وارد کردن تکرار رمزعبور اجباریست")]
        [Display(Name = "تکرار رمزعبور")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

    }
}

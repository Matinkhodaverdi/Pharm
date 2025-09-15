using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.AccountViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage ="وارد کردن ایمیل اجباریست")]
        [EmailAddress]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Required(ErrorMessage = "وارد کردن رمزعبور جدید اجباریست")]
        [Display(Name = "رمزعبور جدید")]
        [DataType(DataType.Password)]
        [StringLength(40,MinimumLength = 8 ,ErrorMessage ="مقدار{0} نباید بیشتر از {1} کاراکتر باشد")]
        [Compare("ConfirmPassword",ErrorMessage ="تکرار رمز عبور با رمزعبور مطابقت ندارد")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "وارد کردن تکرار رمزعبور اجباریست")]      
        [Display(Name = "تکرار رمزعبور جدید")]
        [DataType(DataType.Password)]
        public string ConfirmNewPassword { get; set; }
    }
}

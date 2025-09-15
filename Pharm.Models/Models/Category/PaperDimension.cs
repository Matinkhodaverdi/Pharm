using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Category
{
    public class PaperDimension
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن طول اجباریست")]
        [Display(Name = "طول")]
        public string Length { get; set; }

        [Required(ErrorMessage = "وارد کردن عرض اجباریست")]
        [Display(Name = "عرض")]
        public string Width { get; set; }

        [Display(Name = "کانال نوارکاغذی")]
        [Required(ErrorMessage = "انتخاب کانال نوارکاغذی اجباریست")]
        public int PaperChannelId { get; set; }

        [ForeignKey("PaperChannelId")]
        [ValidateNever]
        public PaperChannel PaperChannel { get; set; }
    }
}



using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models
{
    public class Prosthesis:BaseEntity
    {
        [Required(ErrorMessage = "وارد کردن نام پروتز سینه اجباریست")]
        [Display(Name = "نام پروتز سینه")]
        public string Name { get; set; }

        [Required(ErrorMessage = "وارد کردن سایز اجباریست")]
        [Display(Name = "سایز")]
        public int Size { get; set; }

        [Required(ErrorMessage = "وارد کردن اندازه سرتاسری تا ستون فقرات اجباریست")]
        [Display(Name = " اندازه سرتاسری تا ستون فقرات(نیمه بدن)")]
        public int OverallSize { get; set; }

        [Required(ErrorMessage = "وارد کردن اندازه سرتاسری زیرسینه اجباریست")]
        [Display(Name = "اندازه سرتاسری زیرسینه")]
        public int UnderbustSize { get; set; }

        [Display(Name = "انتخاب پروتز سینه")]
        [Required(ErrorMessage = "انتخاب پروتز سینه اجباریست")]
        public int ProsthesisCategoryId { get; set; }

        [ForeignKey("ProsthesisCategoryId")]
        [ValidateNever]
        public ProsthesisCategory ProsthesisCategory { get; set; }

    }
}

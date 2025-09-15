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
    public class Physiotherapy: BaseEntity
    {
        [Display(Name = "نام فیزیوتراپی")]
        [Required(ErrorMessage = "وارد کردن نام فیزیوتراپی اجباریست.")]
        public string Name { get; set; }

        [Display(Name = " قابلیت")]
        [Required(ErrorMessage = "وارد کردن قابلیت فیزیوتراپی اجباریست.")]
        public string Ability { get; set; }

        [Display(Name = "گارانتی")]
        [Required(ErrorMessage = "اوارد کردن گارانتی اجباریست.")]
        public string Warranty { get; set; }


        [Display(Name="انتخاب فیزیوتراپی")]
        [Required(ErrorMessage ="انتخاب فیزیوتراپی اجباریست.")]
        public int PhysiotherapyCategoryId { get; set; }
        [ForeignKey("PhysiotherapyCategoryId")]
        [ValidateNever]
        public PhysiotherapyCategory PhysiotherapyCategory { get; set; }
    }
}

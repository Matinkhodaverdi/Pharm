using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.ShoppingCart
{
    public class ShoppingCartAcupunctureNeedle
    {
        
        public int Id { get; set; }
        public int AcupunctureNeedleId {  get; set; }

        [ForeignKey("AcupunctureNeedleId")]
        [ValidateNever]
        public AcupunctureNeedle AcupunctureNeedle { get; set; }

        public string ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        [Range(1,500,ErrorMessage ="تعداد محصول را بین 1 تا 500 عدد انتخاب کنید")]
        public int Count {  get; set; }

        public double Price {  get; set; }
    }
}

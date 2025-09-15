using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.ShoppingCartVM
{
    public class ShoppingCartDentalMollageVM
    {

        public double CartTotal { get; set; }
        public IEnumerable<ShoppingCartDentalMollage> ListCart { get; set; }
    }
}

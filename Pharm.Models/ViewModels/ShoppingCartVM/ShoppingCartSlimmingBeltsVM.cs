using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.ShoppingCartVM
{
    public class ShoppingCartSlimmingBeltsVM
    {

        public double CartTotal { get; set; }
        public IEnumerable<ShoppingCartSlimmingBelts> ListCart { get; set; }
    }
}

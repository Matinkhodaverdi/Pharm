using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.ShoppingCartVM
{
    public class ShoppingCartGloveVM
    {

        public double CartTotal { get; set; }
        public IEnumerable<ShoppingCartGlove> ListCart { get; set; }
    }
}

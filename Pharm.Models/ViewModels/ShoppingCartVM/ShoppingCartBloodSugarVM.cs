using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.ViewModels.ShoppingCartVM
{
    public class ShoppingCartBloodSugarVM
    {

        public double CartTotal { get; set; }
        public IEnumerable<ShoppingCartBloodSugar> ListCart { get; set; }
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartPhysiotherapyServices
    {
        public void Add(ShoppingCartPhysiotherapy entity);
        public IEnumerable<ShoppingCartPhysiotherapy> GetAll(string? id);
        public ShoppingCartPhysiotherapy GetFirstOrDefault(Expression<Func<ShoppingCartPhysiotherapy, bool>> filter);
        public void Update(ShoppingCartPhysiotherapy entity);
        public void Remove(ShoppingCartPhysiotherapy entity);
        int IncrementCount(ShoppingCartPhysiotherapy shoppingCartPhysiotherapy, int count);
        int DescrementCount(ShoppingCartPhysiotherapy shoppingCartPhysiotherapy, int count);
    }
}

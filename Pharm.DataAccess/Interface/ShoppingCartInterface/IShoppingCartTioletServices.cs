using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartTioletServices
    {
        public void Add(ShoppingCartTiolet entity);
        public IEnumerable<ShoppingCartTiolet> GetAll(string? id);
        public ShoppingCartTiolet GetFirstOrDefault(Expression<Func<ShoppingCartTiolet, bool>> filter);
        public void Update(ShoppingCartTiolet entity);
        public void Remove(ShoppingCartTiolet entity);
        int IncrementCount(ShoppingCartTiolet shoppingCartTiolet, int count);
        int DescrementCount(ShoppingCartTiolet shoppingCartTiolet, int count);
    }
}

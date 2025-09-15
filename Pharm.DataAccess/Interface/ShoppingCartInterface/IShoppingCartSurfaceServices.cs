using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartSurfaceServices
    {
        public void Add(ShoppingCartSurface entity);
        public void Remove(ShoppingCartSurface entity);
        public IEnumerable<ShoppingCartSurface> GetAll(string? id);
        public ShoppingCartSurface GetFirstOrDefault(Expression<Func<ShoppingCartSurface, bool>> filter);
        public void Update(ShoppingCartSurface entity);
        int IncrementCount(ShoppingCartSurface shoppingCartSurface, int count);
        int DecrementCount(ShoppingCartSurface shoppingCartSurface, int count);

    }
}

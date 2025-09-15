using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartWheelchairServices
    {
        public void Add(ShoppingCartWheelchair entity);
        public IEnumerable<ShoppingCartWheelchair> GetAll(string? id);
        public ShoppingCartWheelchair GetFirstOrDefault(Expression<Func<ShoppingCartWheelchair, bool>> filter);
        public void Update(ShoppingCartWheelchair entity);
        public void Remove(ShoppingCartWheelchair entity);
        int IncrementCount(ShoppingCartWheelchair shoppingCartWheelchair, int count);
        int DescrementCount(ShoppingCartWheelchair shoppingCartWheelchair, int count);
    }
}

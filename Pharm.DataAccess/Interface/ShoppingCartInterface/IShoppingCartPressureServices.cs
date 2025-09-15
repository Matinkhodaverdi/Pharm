using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartPressureServices
    {
        public void Add(ShoppingCartPressure entity);
        public void Remove(ShoppingCartPressure entity);   
        public IEnumerable<ShoppingCartPressure> GetAll(string? id);
        public ShoppingCartPressure GetFirstOrDefault(Expression<Func<ShoppingCartPressure, bool>> filter);
        public void Update(ShoppingCartPressure entity);
        int IncrementCount(ShoppingCartPressure shoppingCartPressure, int count);
        int DescrementCount(ShoppingCartPressure shoppingCartPressure, int count);
    }
}

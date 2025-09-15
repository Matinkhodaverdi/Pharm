using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartMollageBreathingServices
    {
        public void Add(ShoppingCartMollageBreathing entity);
        public void Remove(ShoppingCartMollageBreathing entity);   
        public IEnumerable<ShoppingCartMollageBreathing> GetAll(string? id);
        public ShoppingCartMollageBreathing GetFirstOrDefault(Expression<Func<ShoppingCartMollageBreathing, bool>> filter);
        public void Update(ShoppingCartMollageBreathing entity);
        int IncrementCount(ShoppingCartMollageBreathing shoppingCartMollageBreathing, int count);
        int DescrementCount(ShoppingCartMollageBreathing shoppingCartMollageBreathing, int count);
    }
}

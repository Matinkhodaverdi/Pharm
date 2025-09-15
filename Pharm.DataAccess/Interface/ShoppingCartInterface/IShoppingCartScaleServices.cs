using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartScaleServices
    {
        public void Add(ShoppingCartScale entity);
        public void Remove(ShoppingCartScale entity);   
        public IEnumerable<ShoppingCartScale> GetAll(string? id);
        public ShoppingCartScale GetFirstOrDefault(Expression<Func<ShoppingCartScale, bool>> filter);
        public void Update(ShoppingCartScale entity);
        int IncrementCount(ShoppingCartScale shoppingCartScale, int count);
        int DescrementCount(ShoppingCartScale shoppingCartScale,int count);
    }
}

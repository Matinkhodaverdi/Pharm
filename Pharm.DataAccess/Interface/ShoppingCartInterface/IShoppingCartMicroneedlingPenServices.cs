using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartMicroneedlingPenServices
    {
        public void Add(ShoppingCartMicroneedlingPen entity);
        public void Remove(ShoppingCartMicroneedlingPen entity);   
        public IEnumerable<ShoppingCartMicroneedlingPen> GetAll(string? id);
        public ShoppingCartMicroneedlingPen GetFirstOrDefault(Expression<Func<ShoppingCartMicroneedlingPen, bool>> filter);
        public void Update(ShoppingCartMicroneedlingPen entity);
        int IncrementCount(ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen, int count);
        int DescrementCount(ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen,int count);
    }
}

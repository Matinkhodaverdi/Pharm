using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartLiftServices
    {
        public void Add(ShoppingCartLift entity);
        public IEnumerable<ShoppingCartLift> GetAll(string? id);
        public ShoppingCartLift GetFirstOrDefault(Expression<Func<ShoppingCartLift, bool>> filter);
        public void Update(ShoppingCartLift entity);
        public void Remove(ShoppingCartLift entity);
        int IncrementCount(ShoppingCartLift shoppingCartLift, int count);
        int DescrementCount(ShoppingCartLift shoppingCartLift, int count);
    }
}

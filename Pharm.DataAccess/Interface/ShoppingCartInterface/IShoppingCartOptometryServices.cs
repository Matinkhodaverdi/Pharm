using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartOptometryServices
    {
        public void Add(ShoppingCartOptometry entity);
        public void Remove(ShoppingCartOptometry entity);
        public void Update(ShoppingCartOptometry entity);
        public IEnumerable<ShoppingCartOptometry> GetAll(string? id);
        public ShoppingCartOptometry GetFirstOrDefault(Expression<Func<ShoppingCartOptometry, bool>> filter);
        int IncrementCount(ShoppingCartOptometry shoppingCartOptometry, int count);
        int DescrementCount(ShoppingCartOptometry shoppingCartOptometry, int count);
    }
}

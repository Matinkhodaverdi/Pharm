using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartFumigationServices
    {
        public void Add(ShoppingCartFumigation entity);
        public void Remove(ShoppingCartFumigation entity);
        public void Update(ShoppingCartFumigation entity);
        public IEnumerable<ShoppingCartFumigation> GetAll(string? id);
        public ShoppingCartFumigation GetFirstOrDefault(Expression<Func<ShoppingCartFumigation, bool>> filter);
        int IncrementCount(ShoppingCartFumigation shoppingCartFumigation, int count);
        int DescrementCount(ShoppingCartFumigation shoppingCartFumigation, int count);
    }
}

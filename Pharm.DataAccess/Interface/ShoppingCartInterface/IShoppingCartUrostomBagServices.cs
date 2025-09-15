using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartUrostomBagServices
    {
        public void Add(ShoppingCartUrostomBag entity);
        public void Remove(ShoppingCartUrostomBag entity);   
        public IEnumerable<ShoppingCartUrostomBag> GetAll(string? id);
        public ShoppingCartUrostomBag GetFirstOrDefault(Expression<Func<ShoppingCartUrostomBag, bool>> filter);
        public void Update(ShoppingCartUrostomBag entity);
        int IncrementCount(ShoppingCartUrostomBag shoppingCartUrostomBag, int count);
        int DescrementCount(ShoppingCartUrostomBag shoppingCartUrostomBag, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartSurgicalBraServices
    {
        public void Add(ShoppingCartSurgicalBra entity);
        public void Remove(ShoppingCartSurgicalBra entity);   
        public IEnumerable<ShoppingCartSurgicalBra> GetAll(string? id);
        public ShoppingCartSurgicalBra GetFirstOrDefault(Expression<Func<ShoppingCartSurgicalBra, bool>> filter);
        public void Update(ShoppingCartSurgicalBra entity);
        int IncrementCount(ShoppingCartSurgicalBra shoppingCartSurgicalBra, int count);
        int DescrementCount(ShoppingCartSurgicalBra shoppingCartSurgicalBra, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartPurificationServices
    {
        public void Add(ShoppingCartPurification entity);
        public void Remove(ShoppingCartPurification entity);
        public void Update(ShoppingCartPurification entity);
        public IEnumerable<ShoppingCartPurification> GetAll(string? id);
        public ShoppingCartPurification GetFirstOrDefault(Expression<Func<ShoppingCartPurification, bool>> filter);
        int IncrementCount(ShoppingCartPurification shoppingCartPurification, int count);
        int DescrementCount(ShoppingCartPurification shoppingCartPurification, int count);
    }
}

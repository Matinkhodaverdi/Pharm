using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartTrollyServices
    {
        public void Add(ShoppingCartTrolly entity);
        public void Remove(ShoppingCartTrolly entity);   
        public IEnumerable<ShoppingCartTrolly> GetAll(string? id);
        public ShoppingCartTrolly GetFirstOrDefault(Expression<Func<ShoppingCartTrolly, bool>> filter);
        public void Update(ShoppingCartTrolly entity);
        int IncrementCount(ShoppingCartTrolly shoppingCartTrolly, int count);
        int DescrementCount(ShoppingCartTrolly shoppingCartTrolly, int count);
    }
}

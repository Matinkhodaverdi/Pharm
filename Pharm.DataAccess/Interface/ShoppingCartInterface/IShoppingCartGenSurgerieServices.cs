using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartGenSurgerieServices
    {
        public void Add(ShoppingCartGenSurgerie entity);
        public void Remove(ShoppingCartGenSurgerie entity);   
        public IEnumerable<ShoppingCartGenSurgerie> GetAll(string? id);
        public ShoppingCartGenSurgerie GetFirstOrDefault(Expression<Func<ShoppingCartGenSurgerie, bool>> filter);
        public void Update(ShoppingCartGenSurgerie entity);
        int IncrementCount(ShoppingCartGenSurgerie shoppingCartGenSurgerie, int count);
        int DescrementCount(ShoppingCartGenSurgerie shoppingCartGenSurgerie, int count);
    }
}

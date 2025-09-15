using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartWashingSetServices
    {
        public void Add(ShoppingCartWashingSet entity);
        public void Remove(ShoppingCartWashingSet entity);   
        public IEnumerable<ShoppingCartWashingSet> GetAll(string? id);
        public ShoppingCartWashingSet GetFirstOrDefault(Expression<Func<ShoppingCartWashingSet, bool>> filter);
        public void Update(ShoppingCartWashingSet entity);
        int IncrementCount(ShoppingCartWashingSet shoppingCartWashingSet, int count);
        int DescrementCount(ShoppingCartWashingSet shoppingCartWashingSet, int count);
    }
}

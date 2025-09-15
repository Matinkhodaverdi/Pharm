using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartSlimmingBeltsServices
    {
        public void Add(ShoppingCartSlimmingBelts entity);
        public void Remove(ShoppingCartSlimmingBelts entity);   
        public IEnumerable<ShoppingCartSlimmingBelts> GetAll(string? id);
        public ShoppingCartSlimmingBelts GetFirstOrDefault(Expression<Func<ShoppingCartSlimmingBelts, bool>> filter);
        public void Update(ShoppingCartSlimmingBelts entity);
        int IncrementCount(ShoppingCartSlimmingBelts shoppingCartSlimmingBelts, int count);
        int DescrementCount(ShoppingCartSlimmingBelts shoppingCartSlimmingBelts, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartGloveServices
    {
        public void Add(ShoppingCartGlove entity);
        public void Remove(ShoppingCartGlove entity);   
        public IEnumerable<ShoppingCartGlove> GetAll(string? id);
        public ShoppingCartGlove GetFirstOrDefault(Expression<Func<ShoppingCartGlove, bool>> filter);
        public void Update(ShoppingCartGlove entity);
        int IncrementCount(ShoppingCartGlove shoppingCartGlove, int count);
        int DescrementCount(ShoppingCartGlove shoppingCartGlove, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartEpiduralNeedleServices
    {
        public void Add(ShoppingCartEpiduralNeedle entity);
        public void Remove(ShoppingCartEpiduralNeedle entity);   
        public IEnumerable<ShoppingCartEpiduralNeedle> GetAll(string? id);
        public ShoppingCartEpiduralNeedle GetFirstOrDefault(Expression<Func<ShoppingCartEpiduralNeedle, bool>> filter);
        public void Update(ShoppingCartEpiduralNeedle entity);
        int IncrementCount(ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle, int count);
        int DescrementCount(ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle, int count);
    }
}

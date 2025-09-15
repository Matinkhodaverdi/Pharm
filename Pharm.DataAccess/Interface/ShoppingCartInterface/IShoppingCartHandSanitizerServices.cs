using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartHandSanitizerServices
    {
        public void Add(ShoppingCartHandSanitizer entity);
        public void Remove(ShoppingCartHandSanitizer entity);   
        public IEnumerable<ShoppingCartHandSanitizer> GetAll(string? id);
        public ShoppingCartHandSanitizer GetFirstOrDefault(Expression<Func<ShoppingCartHandSanitizer, bool>> filter);
        public void Update(ShoppingCartHandSanitizer entity);
        int IncrementCount(ShoppingCartHandSanitizer shoppingCartHandSanitizer, int count);
        int DescrementCount(ShoppingCartHandSanitizer shoppingCartHandSanitizer, int count);
    }
}

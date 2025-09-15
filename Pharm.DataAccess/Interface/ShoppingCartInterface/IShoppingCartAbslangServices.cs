using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartAbslangServices
    {
        public void Add(ShoppingCartAbslang entity);
        public void Remove(ShoppingCartAbslang entity);   
        public IEnumerable<ShoppingCartAbslang> GetAll(string? id);
        public ShoppingCartAbslang GetFirstOrDefault(Expression<Func<ShoppingCartAbslang, bool>> filter);
        public void Update(ShoppingCartAbslang entity);
        int IncrementCount(ShoppingCartAbslang shoppingCartAbslang, int count);
        int DescrementCount(ShoppingCartAbslang shoppingCartAbslang, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartProsthesiseServices
    {
        public void Add(ShoppingCartProsthesise entity);
        public void Remove(ShoppingCartProsthesise entity);   
        public IEnumerable<ShoppingCartProsthesise> GetAll(string? id);
        public ShoppingCartProsthesise GetFirstOrDefault(Expression<Func<ShoppingCartProsthesise, bool>> filter);
        public void Update(ShoppingCartProsthesise entity);
        int IncrementCount(ShoppingCartProsthesise shoppingCartProsthesise, int count);
        int DescrementCount(ShoppingCartProsthesise shoppingCartProsthesise, int count);
    }
}

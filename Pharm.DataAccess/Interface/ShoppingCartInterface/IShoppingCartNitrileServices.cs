using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartNitrileServices
    {
        public void Add(ShoppingCartNitrile entity);
        public void Remove(ShoppingCartNitrile entity);   
        public IEnumerable<ShoppingCartNitrile> GetAll(string? id);
        public ShoppingCartNitrile GetFirstOrDefault(Expression<Func<ShoppingCartNitrile, bool>> filter);
        public void Update(ShoppingCartNitrile entity);
        int IncrementCount(ShoppingCartNitrile shoppingCartNitrile, int count);
        int DescrementCount(ShoppingCartNitrile shoppingCartNitrile, int count);
    }
}

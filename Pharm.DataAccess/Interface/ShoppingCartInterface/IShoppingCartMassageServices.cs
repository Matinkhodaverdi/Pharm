using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartMassageServices
    {
        public void Add(ShoppingCartMassage entity);
        public void Remove(ShoppingCartMassage entity);   
        public IEnumerable<ShoppingCartMassage> GetAll(string? id);
        public ShoppingCartMassage GetFirstOrDefault(Expression<Func<ShoppingCartMassage, bool>> filter);
        public void Update(ShoppingCartMassage entity);
        int IncrementCount(ShoppingCartMassage shoppingCartMassage, int count);
        int DescrementCount(ShoppingCartMassage shoppingCartMassage, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartEyeMollageServices
    {
        public void Add(ShoppingCartEyeMollage entity);
        public void Remove(ShoppingCartEyeMollage entity);   
        public IEnumerable<ShoppingCartEyeMollage> GetAll(string? id);
        public ShoppingCartEyeMollage GetFirstOrDefault(Expression<Func<ShoppingCartEyeMollage, bool>> filter);
        public void Update(ShoppingCartEyeMollage entity);
        int IncrementCount(ShoppingCartEyeMollage shoppingCartEyeMollage, int count);
        int DescrementCount(ShoppingCartEyeMollage shoppingCartEyeMollage, int count);
    }
}

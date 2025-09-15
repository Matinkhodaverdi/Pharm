using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartMuscleMollageServices
    {
        public void Add(ShoppingCartMuscleMollage entity);
        public void Remove(ShoppingCartMuscleMollage entity);   
        public IEnumerable<ShoppingCartMuscleMollage> GetAll(string? id);
        public ShoppingCartMuscleMollage GetFirstOrDefault(Expression<Func<ShoppingCartMuscleMollage, bool>> filter);
        public void Update(ShoppingCartMuscleMollage entity);
        int IncrementCount(ShoppingCartMuscleMollage shoppingCartMuscleMollage, int count);
        int DescrementCount(ShoppingCartMuscleMollage shoppingCartMuscleMollage, int count);
    }
}

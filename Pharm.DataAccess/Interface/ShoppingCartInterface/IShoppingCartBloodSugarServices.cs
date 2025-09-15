using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartBloodSugarServices
    {
        public void Add(ShoppingCartBloodSugar entity);
        public IEnumerable<ShoppingCartBloodSugar> GetAll(string? id);
        public ShoppingCartBloodSugar GetFirstOrDefault(Expression<Func<ShoppingCartBloodSugar, bool>> filter);
        public void Update(ShoppingCartBloodSugar entity);
        public void Remove(ShoppingCartBloodSugar entity);
        int IncrementCount(ShoppingCartBloodSugar shoppingCartBloodSugar, int count);
        int DescrementCount(ShoppingCartBloodSugar shoppingCartBloodSugar, int count);
    }
}

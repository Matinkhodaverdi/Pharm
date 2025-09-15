using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartDentalMollageServices
    {
        public void Add(ShoppingCartDentalMollage entity);
        public void Remove(ShoppingCartDentalMollage entity);   
        public IEnumerable<ShoppingCartDentalMollage> GetAll(string? id);
        public ShoppingCartDentalMollage GetFirstOrDefault(Expression<Func<ShoppingCartDentalMollage, bool>> filter);
        public void Update(ShoppingCartDentalMollage entity);
        int IncrementCount(ShoppingCartDentalMollage shoppingCartDentalMollage, int count);
        int DescrementCount(ShoppingCartDentalMollage shoppingCartDentalMollage, int count);
    }
}

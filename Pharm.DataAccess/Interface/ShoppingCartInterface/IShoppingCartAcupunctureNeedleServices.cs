using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartAcupunctureNeedleServices
    {
        public void Add(ShoppingCartAcupunctureNeedle entity);
        public void Remove(ShoppingCartAcupunctureNeedle entity);   
        public IEnumerable<ShoppingCartAcupunctureNeedle> GetAll(string? id);
        public ShoppingCartAcupunctureNeedle GetFirstOrDefault(Expression<Func<ShoppingCartAcupunctureNeedle, bool>> filter);
        public void Update(ShoppingCartAcupunctureNeedle entity);
        int IncrementCount(ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle, int count);
        int DescrementCount(ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle, int count);
    }
}

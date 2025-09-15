using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartThermometerServices
    {
        public void Add(ShoppingCartThermometer entity);
        public void Remove(ShoppingCartThermometer entity);
        public IEnumerable<ShoppingCartThermometer> GetAll(string? id);
        public ShoppingCartThermometer GetFirstOrDefault(Expression<Func<ShoppingCartThermometer, bool>> filter);
        public void Update(ShoppingCartThermometer entity);
        int IncrementCount(ShoppingCartThermometer shoppingCartThermometer, int count);
        int DescrementCount(ShoppingCartThermometer shoppingCartThermometer, int count);
    }
}

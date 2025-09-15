using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartNasalTamponServices
    {
        public void Add(ShoppingCartNasalTampon entity);
        public void Remove(ShoppingCartNasalTampon entity);   
        public IEnumerable<ShoppingCartNasalTampon> GetAll(string? id);
        public ShoppingCartNasalTampon GetFirstOrDefault(Expression<Func<ShoppingCartNasalTampon, bool>> filter);
        public void Update(ShoppingCartNasalTampon entity);
        int IncrementCount(ShoppingCartNasalTampon shoppingCartNasalTampon, int count);
        int DescrementCount(ShoppingCartNasalTampon shoppingCartNasalTampon, int count);
    }
}

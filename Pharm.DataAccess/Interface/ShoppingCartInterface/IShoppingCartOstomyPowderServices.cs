using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartOstomyPowderServices
    {
        public void Add(ShoppingCartOstomyPowder entity);
        public void Remove(ShoppingCartOstomyPowder entity);   
        public IEnumerable<ShoppingCartOstomyPowder> GetAll(string? id);
        public ShoppingCartOstomyPowder GetFirstOrDefault(Expression<Func<ShoppingCartOstomyPowder, bool>> filter);
        public void Update(ShoppingCartOstomyPowder entity);
        int IncrementCount(ShoppingCartOstomyPowder shoppingCartOstomyPowder, int count);
        int DescrementCount(ShoppingCartOstomyPowder shoppingCartOstomyPowder, int count);
    }
}

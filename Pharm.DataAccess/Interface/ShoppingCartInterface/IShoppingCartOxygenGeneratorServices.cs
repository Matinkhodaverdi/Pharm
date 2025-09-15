using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartOxygenGeneratorServices
    {
        public void Add(ShoppingCartOxygenGenerator entity);
        public void Remove(ShoppingCartOxygenGenerator entity);
        public void Update(ShoppingCartOxygenGenerator entity);
        public IEnumerable<ShoppingCartOxygenGenerator> GetAll(string? id);
        public ShoppingCartOxygenGenerator GetFirstOrDefault(Expression<Func<ShoppingCartOxygenGenerator, bool>> filter);
        int IncrementCount(ShoppingCartOxygenGenerator shoppingCartOxygenGenerator, int count);
        int DescrementCount(ShoppingCartOxygenGenerator shoppingCartOxygenGenerator, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartSutureThreadServices
    {
        public void Add(ShoppingCartSutureThread entity);
        public void Remove(ShoppingCartSutureThread entity);   
        public IEnumerable<ShoppingCartSutureThread> GetAll(string? id);
        public ShoppingCartSutureThread GetFirstOrDefault(Expression<Func<ShoppingCartSutureThread, bool>> filter);
        public void Update(ShoppingCartSutureThread entity);
        int IncrementCount(ShoppingCartSutureThread ShoppingCartSutureThread, int count);
        int DescrementCount(ShoppingCartSutureThread ShoppingCartSutureThread,int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartOstomyPasteServices
    {
        public void Add(ShoppingCartOstomyPaste entity);
        public void Remove(ShoppingCartOstomyPaste entity);   
        public IEnumerable<ShoppingCartOstomyPaste> GetAll(string? id);
        public ShoppingCartOstomyPaste GetFirstOrDefault(Expression<Func<ShoppingCartOstomyPaste, bool>> filter);
        public void Update(ShoppingCartOstomyPaste entity);
        int IncrementCount(ShoppingCartOstomyPaste shoppingCartOstomyPaste, int count);
        int DescrementCount(ShoppingCartOstomyPaste shoppingCartOstomyPaste, int count);
    }
}

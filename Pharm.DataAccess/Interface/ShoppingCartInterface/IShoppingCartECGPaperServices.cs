using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartECGPaperServices
    {
        public void Add(ShoppingCartECGPaper entity);
        public void Remove(ShoppingCartECGPaper entity);   
        public IEnumerable<ShoppingCartECGPaper> GetAll(string? id);
        public ShoppingCartECGPaper GetFirstOrDefault(Expression<Func<ShoppingCartECGPaper, bool>> filter);
        public void Update(ShoppingCartECGPaper entity);
        int IncrementCount(ShoppingCartECGPaper shoppingCartECGPaper, int count);
        int DescrementCount(ShoppingCartECGPaper shoppingCartECGPaper, int count);
    }
}

using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartLatexServices
    {
        public void Add(ShoppingCartLatex entity);
        public void Remove(ShoppingCartLatex entity);   
        public IEnumerable<ShoppingCartLatex> GetAll(string? id);
        public ShoppingCartLatex GetFirstOrDefault(Expression<Func<ShoppingCartLatex, bool>> filter);
        public void Update(ShoppingCartLatex entity);
        int IncrementCount(ShoppingCartLatex shoppingCartLatex, int count);
        int DescrementCount(ShoppingCartLatex shoppingCartLatex, int count);
    }
}

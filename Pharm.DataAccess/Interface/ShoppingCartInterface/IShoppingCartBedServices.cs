using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.ShoppingCartInterface
{
    public interface IShoppingCartBedServices
    {
        public void Add(ShoppingCartBed entity);
        public void Remove(ShoppingCartBed entity);   
        public IEnumerable<ShoppingCartBed> GetAll(string? id);
        public ShoppingCartBed GetFirstOrDefault(Expression<Func<ShoppingCartBed, bool>> filter);
        public void Update(ShoppingCartBed entity);
        int IncrementCount(ShoppingCartBed shoppingCartBed, int count);
        int DescrementCount(ShoppingCartBed shoppingCartBed,int count);
    }
}

using Microsoft.EntityFrameworkCore;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services.ShoppingCartServices
{
    public class ShoppingCartSlimmingBeltsServices : IShoppingCartSlimmingBeltsServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartSlimmingBeltsServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartSlimmingBelts entity)
        {
            _db.ShoppingCartSlimmingBelts.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartSlimmingBelts shoppingCartSlimmingBelts, int count)
        {
            shoppingCartSlimmingBelts.Count -= count;
            _db.SaveChanges();
            return shoppingCartSlimmingBelts.Count;
        }

        public IEnumerable<ShoppingCartSlimmingBelts> GetAll(string? id)
        {
            IEnumerable<ShoppingCartSlimmingBelts> query = _db.ShoppingCartSlimmingBelts.Where(x => x.ApplicationUserId == id).Include(x=> x.SlimmingBelt);
            return query;
        }

        public ShoppingCartSlimmingBelts GetFirstOrDefault(Expression<Func<ShoppingCartSlimmingBelts, bool>> filter)
        {
            IQueryable<ShoppingCartSlimmingBelts> query = _db.ShoppingCartSlimmingBelts;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartSlimmingBelts shoppingCartSlimmingBelts, int count)
        {
            shoppingCartSlimmingBelts.Count += count;
            _db.SaveChanges();
            return shoppingCartSlimmingBelts.Count;
        }

        public void Remove(ShoppingCartSlimmingBelts entity)
        {
            _db.ShoppingCartSlimmingBelts.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartSlimmingBelts entity)
        {
            _db.ShoppingCartSlimmingBelts.Update(entity);
            _db.SaveChanges();
        }
    }
}

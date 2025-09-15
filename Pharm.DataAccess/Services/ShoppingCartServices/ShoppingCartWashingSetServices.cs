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
    public class ShoppingCartWashingSetServices : IShoppingCartWashingSetServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartWashingSetServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartWashingSet entity)
        {
            _db.ShoppingCartWashingSets.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartWashingSet shoppingCartWashingSet, int count)
        {
            shoppingCartWashingSet.Count -= count;
            _db.SaveChanges();
            return shoppingCartWashingSet.Count;
        }

        public IEnumerable<ShoppingCartWashingSet> GetAll(string? id)
        {
            IEnumerable<ShoppingCartWashingSet> query = _db.ShoppingCartWashingSets.Where(x => x.ApplicationUserId == id).Include(x=> x.WashingSet);
            return query;
        }

        public ShoppingCartWashingSet GetFirstOrDefault(Expression<Func<ShoppingCartWashingSet, bool>> filter)
        {
            IQueryable<ShoppingCartWashingSet> query = _db.ShoppingCartWashingSets;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartWashingSet shoppingCartWashingSet, int count)
        {
            shoppingCartWashingSet.Count += count;
            _db.SaveChanges();
            return shoppingCartWashingSet.Count;
        }

        public void Remove(ShoppingCartWashingSet entity)
        {
            _db.ShoppingCartWashingSets.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartWashingSet entity)
        {
            _db.ShoppingCartWashingSets.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartLiftServices : IShoppingCartLiftServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartLiftServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartLift entity)
        {
            _db.ShoppingCartLifts.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartLift shoppingCartLift, int count)
        {
            shoppingCartLift.Count -= count;
            _db.SaveChanges();
            return shoppingCartLift.Count;

        }

        public IEnumerable<ShoppingCartLift> GetAll(string? id)
        {
            IEnumerable<ShoppingCartLift> query = _db.ShoppingCartLifts.Where(x => x.ApplicationUserId == id).Include(x => x.Lift);
            return query;
        }

        public ShoppingCartLift GetFirstOrDefault(Expression<Func<ShoppingCartLift, bool>> filter)
        {
            IQueryable<ShoppingCartLift> query = _db.ShoppingCartLifts;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartLift shoppingCartLift, int count)
        {
            shoppingCartLift.Count += count;
            _db.SaveChanges();
            return shoppingCartLift.Count;
        }

        public void Remove(ShoppingCartLift entity)
        {
            _db.ShoppingCartLifts.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartLift entity)
        {
            _db.ShoppingCartLifts.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartMollageBreathingServices : IShoppingCartMollageBreathingServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartMollageBreathingServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartMollageBreathing entity)
        {
            _db.ShoppingCartMollageBreathings.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartMollageBreathing shoppingCartMollageBreathing, int count)
        {
            shoppingCartMollageBreathing.Count -= count;
            _db.SaveChanges();
            return shoppingCartMollageBreathing.Count;
        }

        public IEnumerable<ShoppingCartMollageBreathing> GetAll(string? id)
        {
            IEnumerable<ShoppingCartMollageBreathing> query = _db.ShoppingCartMollageBreathings.Where(x => x.ApplicationUserId == id).Include(x=> x.MollageBreathing);
            return query;
        }

        public ShoppingCartMollageBreathing GetFirstOrDefault(Expression<Func<ShoppingCartMollageBreathing, bool>> filter)
        {
            IQueryable<ShoppingCartMollageBreathing> query = _db.ShoppingCartMollageBreathings;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartMollageBreathing shoppingCartMollageBreathing, int count)
        {
            shoppingCartMollageBreathing.Count += count;
            _db.SaveChanges();
            return shoppingCartMollageBreathing.Count;
        }

        public void Remove(ShoppingCartMollageBreathing entity)
        {
            _db.ShoppingCartMollageBreathings.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartMollageBreathing entity)
        {
            _db.ShoppingCartMollageBreathings.Update(entity);
            _db.SaveChanges();
        }
    }
}

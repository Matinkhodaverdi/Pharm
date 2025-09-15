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
    public class ShoppingCartWheelchairServices : IShoppingCartWheelchairServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartWheelchairServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartWheelchair entity)
        {
            _db.ShoppingCartWheelchairs.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartWheelchair shoppingCartWheelchair, int count)
        {
            shoppingCartWheelchair.Count -= count;
            _db.SaveChanges();
            return shoppingCartWheelchair.Count;

        }

        public IEnumerable<ShoppingCartWheelchair> GetAll(string? id)
        {
            IEnumerable<ShoppingCartWheelchair> query = _db.ShoppingCartWheelchairs.Where(x => x.ApplicationUserId == id).Include(x => x.Wheelchair);
            return query;
        }

        public ShoppingCartWheelchair GetFirstOrDefault(Expression<Func<ShoppingCartWheelchair, bool>> filter)
        {
            IQueryable<ShoppingCartWheelchair> query = _db.ShoppingCartWheelchairs;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartWheelchair shoppingCartWheelchair, int count)
        {
            shoppingCartWheelchair.Count += count;
            _db.SaveChanges();
            return shoppingCartWheelchair.Count;
        }

        public void Remove(ShoppingCartWheelchair entity)
        {
            _db.ShoppingCartWheelchairs.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartWheelchair entity)
        {
            _db.ShoppingCartWheelchairs.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartPressureServices : IShoppingCartPressureServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartPressureServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartPressure entity)
        {
            _db.ShoppingCartPressures.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartPressure shoppingCartPressure, int count)
        {
            shoppingCartPressure.Count -= count;
            _db.SaveChanges();
            return shoppingCartPressure.Count;
        }

        public IEnumerable<ShoppingCartPressure> GetAll(string? id)
        {
            IEnumerable<ShoppingCartPressure> query = _db.ShoppingCartPressures.Where(x => x.ApplicationUserId == id).Include(x=> x.Pressure);
            return query;
        }

        public ShoppingCartPressure GetFirstOrDefault(Expression<Func<ShoppingCartPressure, bool>> filter)
        {
            IQueryable<ShoppingCartPressure> query = _db.ShoppingCartPressures;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartPressure shoppingCartPressure, int count)
        {
            shoppingCartPressure.Count += count;
            _db.SaveChanges();
            return shoppingCartPressure.Count;
        }

        public void Remove(ShoppingCartPressure entity)
        {
            _db.ShoppingCartPressures.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartPressure entity)
        {
            _db.ShoppingCartPressures.Update(entity);
            _db.SaveChanges();
        }
    }
}

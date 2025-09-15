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
    public class ShoppingCartThermometerServices : IShoppingCartThermometerServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartThermometerServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartThermometer entity)
        {
            _db.ShoppingCartThermometers.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartThermometer shoppingCartThermometer, int count)
        {
            shoppingCartThermometer.Count -= count;
            _db.SaveChanges();
            return shoppingCartThermometer.Count;
        }

        public IEnumerable<ShoppingCartThermometer> GetAll(string? id)
        {
            IEnumerable<ShoppingCartThermometer> query = _db.ShoppingCartThermometers.Where(x => x.ApplicationUserId == id).Include(x=> x.Thermometer);
            return query;
        }

        public ShoppingCartThermometer GetFirstOrDefault(Expression<Func<ShoppingCartThermometer, bool>> filter)
        {
            IQueryable<ShoppingCartThermometer> query = _db.ShoppingCartThermometers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartThermometer shoppingCartThermometer, int count)
        {
            shoppingCartThermometer.Count += count;
            _db.SaveChanges();
            return shoppingCartThermometer.Count;
        }

        public void Remove(ShoppingCartThermometer entity)
        {
            _db.ShoppingCartThermometers.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartThermometer entity)
        {
            _db.ShoppingCartThermometers.Update(entity);
            _db.SaveChanges();
        }
    }
}

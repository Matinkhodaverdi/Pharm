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
    public class ShoppingCartNasalTamponServices : IShoppingCartNasalTamponServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartNasalTamponServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartNasalTampon entity)
        {
            _db.ShoppingCartNasalTampons.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartNasalTampon shoppingCartNasalTampon, int count)
        {
            shoppingCartNasalTampon.Count -= count;
            _db.SaveChanges();
            return shoppingCartNasalTampon.Count;
        }

        public IEnumerable<ShoppingCartNasalTampon> GetAll(string? id)
        {
            IEnumerable<ShoppingCartNasalTampon> query = _db.ShoppingCartNasalTampons.Where(x => x.ApplicationUserId == id).Include(x=> x.NasalTampon);
            return query;
        }

        public ShoppingCartNasalTampon GetFirstOrDefault(Expression<Func<ShoppingCartNasalTampon, bool>> filter)
        {
            IQueryable<ShoppingCartNasalTampon> query = _db.ShoppingCartNasalTampons;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartNasalTampon shoppingCartNasalTampon, int count)
        {
            shoppingCartNasalTampon.Count += count;
            _db.SaveChanges();
            return shoppingCartNasalTampon.Count;
        }

        public void Remove(ShoppingCartNasalTampon entity)
        {
            _db.ShoppingCartNasalTampons.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartNasalTampon entity)
        {
            _db.ShoppingCartNasalTampons.Update(entity);
            _db.SaveChanges();
        }
    }
}

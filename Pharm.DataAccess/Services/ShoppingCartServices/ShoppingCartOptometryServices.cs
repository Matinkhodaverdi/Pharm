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
    public class ShoppingCartOptometryServices: IShoppingCartOptometryServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartOptometryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartOptometry entity)
        {
            _db.ShoppingCartOptometries.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartOptometry shoppingCartOptometry, int count)
        {
            shoppingCartOptometry.Count -= count;
            _db.SaveChanges();
            return shoppingCartOptometry.Count;
        }

        public IEnumerable<ShoppingCartOptometry> GetAll(string? id)
        {
            IEnumerable<ShoppingCartOptometry> query = _db.ShoppingCartOptometries.Where(x => x.ApplicationUserId == id).Include(x=> x.Optometry);
            return query;
        }

        public ShoppingCartOptometry GetFirstOrDefault(Expression<Func<ShoppingCartOptometry, bool>> filter)
        {
            IQueryable<ShoppingCartOptometry> query = _db.ShoppingCartOptometries;
            query= query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartOptometry shoppingCartOptometry, int count)
        {
            shoppingCartOptometry.Count += count;
            _db.SaveChanges();
            return shoppingCartOptometry.Count;
        }

        public void Remove(ShoppingCartOptometry entity)
        {
            _db.ShoppingCartOptometries.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartOptometry entity)
        {
            _db.ShoppingCartOptometries.Update(entity);
            _db.SaveChanges();
        }
    }
}

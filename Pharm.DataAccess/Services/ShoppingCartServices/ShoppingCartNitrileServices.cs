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
    public class ShoppingCartNitrileServices : IShoppingCartNitrileServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartNitrileServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartNitrile entity)
        {
            _db.ShoppingCartNitriles.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartNitrile shoppingCartNitrile, int count)
        {
            shoppingCartNitrile.Count -= count;
            _db.SaveChanges();
            return shoppingCartNitrile.Count;
        }

        public IEnumerable<ShoppingCartNitrile> GetAll(string? id)
        {
            IEnumerable<ShoppingCartNitrile> query = _db.ShoppingCartNitriles.Where(x => x.ApplicationUserId == id).Include(x=> x.Nitrile);
            return query;
        }

        public ShoppingCartNitrile GetFirstOrDefault(Expression<Func<ShoppingCartNitrile, bool>> filter)
        {
            IQueryable<ShoppingCartNitrile> query = _db.ShoppingCartNitriles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartNitrile shoppingCartNitrile, int count)
        {
            shoppingCartNitrile.Count += count;
            _db.SaveChanges();
            return shoppingCartNitrile.Count;
        }

        public void Remove(ShoppingCartNitrile entity)
        {
            _db.ShoppingCartNitriles.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartNitrile entity)
        {
            _db.ShoppingCartNitriles.Update(entity);
            _db.SaveChanges();
        }
    }
}

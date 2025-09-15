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
    public class ShoppingCartSurfaceServices:IShoppingCartSurfaceServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartSurfaceServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartSurface entity)
        {
            _db.ShoppingCartSurfaces.Add(entity);
            _db.SaveChanges();
        }

        public int DecrementCount(ShoppingCartSurface shoppingCartSurface, int count)
        {
            shoppingCartSurface.Count -= count;
            _db.SaveChanges();
            return shoppingCartSurface.Count;
        }

        public IEnumerable<ShoppingCartSurface> GetAll(string? id)
        {
            IEnumerable<ShoppingCartSurface> query = _db.ShoppingCartSurfaces.Where(x => x.ApplicationUserId == id).Include(x => x.Surface);
            return query;
        }

        public ShoppingCartSurface GetFirstOrDefault(Expression<Func<ShoppingCartSurface, bool>> filter)
        {
            IQueryable<ShoppingCartSurface> query = _db.ShoppingCartSurfaces;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartSurface shoppingCartSurface, int count)
        {
            shoppingCartSurface.Count += count;
            _db.SaveChanges();
            return shoppingCartSurface.Count;
        }

        public void Remove(ShoppingCartSurface entity)
        {
            _db.ShoppingCartSurfaces.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartSurface entity)
        {
            _db.ShoppingCartSurfaces.Update(entity);
            _db.SaveChanges();
        }
    }
}

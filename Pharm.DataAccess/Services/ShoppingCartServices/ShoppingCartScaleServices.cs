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
    public class ShoppingCartScaleServices:IShoppingCartScaleServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartScaleServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartScale entity)
        {
            _db.ShoppingCartScales.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartScale shoppingCartScale, int count)
        {
           shoppingCartScale.Count -= count;
            _db.SaveChanges();
            return shoppingCartScale.Count;
        }

        public IEnumerable<ShoppingCartScale> GetAll(string? id)
        {
            IEnumerable<ShoppingCartScale> query = _db.ShoppingCartScales.Where(x => x.ApplicationUserId == id).Include(x=> x.Scale);
            return query;
        }

        public ShoppingCartScale GetFirstOrDefault(Expression<Func<ShoppingCartScale, bool>> filter)
        {
            IQueryable<ShoppingCartScale> query = _db.ShoppingCartScales;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartScale shoppingCartScale, int count)
        {
            shoppingCartScale.Count += count;
            _db.SaveChanges();
            return shoppingCartScale.Count;
        }

        public void Remove(ShoppingCartScale entity)
        {
            _db.ShoppingCartScales.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartScale entity)
        {
            _db.ShoppingCartScales.Update(entity);
            _db.SaveChanges();
        }
    }
}

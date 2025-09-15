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
    public class ShoppingCartPurificationServices : IShoppingCartPurificationServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartPurificationServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartPurification entity)
        {
            _db.ShoppingCartPurifications.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartPurification shoppingCartPurification, int count)
        {
            shoppingCartPurification.Count -= count;
            _db.SaveChanges();
            return shoppingCartPurification.Count;

        }

        public IEnumerable<ShoppingCartPurification> GetAll(string? id)
        {
            IEnumerable<ShoppingCartPurification> query = _db.ShoppingCartPurifications.Where(x => x.ApplicationUserId == id).Include(x => x.Purification);
            return query;
        }

        public ShoppingCartPurification GetFirstOrDefault(Expression<Func<ShoppingCartPurification, bool>> filter)
        {
            IQueryable<ShoppingCartPurification> query = _db.ShoppingCartPurifications;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartPurification shoppingCartPurification, int count)
        {
            shoppingCartPurification.Count += count;
            _db.SaveChanges();
            return shoppingCartPurification.Count;
        }

        public void Remove(ShoppingCartPurification entity)
        {
            _db.ShoppingCartPurifications.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartPurification entity)
        {
            _db.ShoppingCartPurifications.Update(entity);
            _db.SaveChanges();
        }
    }
}

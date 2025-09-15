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
    public class ShoppingCartTrollyServices : IShoppingCartTrollyServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartTrollyServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartTrolly entity)
        {
            _db.ShoppingCartTrollies.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartTrolly shoppingCartTrolly, int count)
        {
            shoppingCartTrolly.Count -= count;
            _db.SaveChanges();
            return shoppingCartTrolly.Count;
        }

        public IEnumerable<ShoppingCartTrolly> GetAll(string? id)
        {
            IEnumerable<ShoppingCartTrolly> query = _db.ShoppingCartTrollies.Where(x => x.ApplicationUserId == id).Include(x=> x.Trolley);
            return query;
        }

        public ShoppingCartTrolly GetFirstOrDefault(Expression<Func<ShoppingCartTrolly, bool>> filter)
        {
            IQueryable<ShoppingCartTrolly> query = _db.ShoppingCartTrollies;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartTrolly shoppingCartTrolly, int count)
        {
            shoppingCartTrolly.Count += count;
            _db.SaveChanges();
            return shoppingCartTrolly.Count;
        }

        public void Remove(ShoppingCartTrolly entity)
        {
            _db.ShoppingCartTrollies.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartTrolly entity)
        {
            _db.ShoppingCartTrollies.Update(entity);
            _db.SaveChanges();
        }
    }
}

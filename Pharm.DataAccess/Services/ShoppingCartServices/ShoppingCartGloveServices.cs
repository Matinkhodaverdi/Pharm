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
    public class ShoppingCartGloveServices : IShoppingCartGloveServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartGloveServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartGlove entity)
        {
            _db.ShoppingCartGloves.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartGlove shoppingCartGlove, int count)
        {
            shoppingCartGlove.Count -= count;
            _db.SaveChanges();
            return shoppingCartGlove.Count;
        }

        public IEnumerable<ShoppingCartGlove> GetAll(string? id)
        {
            IEnumerable<ShoppingCartGlove> query = _db.ShoppingCartGloves.Where(x => x.ApplicationUserId == id).Include(x=> x.Glove);
            return query;
        }

        public ShoppingCartGlove GetFirstOrDefault(Expression<Func<ShoppingCartGlove, bool>> filter)
        {
            IQueryable<ShoppingCartGlove> query = _db.ShoppingCartGloves;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartGlove shoppingCartGlove, int count)
        {
            shoppingCartGlove.Count += count;
            _db.SaveChanges();
            return shoppingCartGlove.Count;
        }

        public void Remove(ShoppingCartGlove entity)
        {
            _db.ShoppingCartGloves.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartGlove entity)
        {
            _db.ShoppingCartGloves.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartTioletServices : IShoppingCartTioletServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartTioletServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartTiolet entity)
        {
            _db.ShoppingCartTiolets.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartTiolet shoppingCartTiolet, int count)
        {
            shoppingCartTiolet.Count -= count;
            _db.SaveChanges();
            return shoppingCartTiolet.Count;

        }

        public IEnumerable<ShoppingCartTiolet> GetAll(string? id)
        {
            IEnumerable<ShoppingCartTiolet> query = _db.ShoppingCartTiolets.Where(x => x.ApplicationUserId == id).Include(x => x.Tiolet);
            return query;
        }

        public ShoppingCartTiolet GetFirstOrDefault(Expression<Func<ShoppingCartTiolet, bool>> filter)
        {
            IQueryable<ShoppingCartTiolet> query = _db.ShoppingCartTiolets;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartTiolet shoppingCartTiolet, int count)
        {
            shoppingCartTiolet.Count += count;
            _db.SaveChanges();
            return shoppingCartTiolet.Count;
        }

        public void Remove(ShoppingCartTiolet entity)
        {
            _db.ShoppingCartTiolets.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartTiolet entity)
        {
            _db.ShoppingCartTiolets.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartFumigationServices : IShoppingCartFumigationServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartFumigationServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartFumigation entity)
        {
            _db.ShoppingCartFumigations.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartFumigation shoppingCartFumigation, int count)
        {
            shoppingCartFumigation.Count -= count;
            _db.SaveChanges();
            return shoppingCartFumigation.Count;

        }

        public IEnumerable<ShoppingCartFumigation> GetAll(string? id)
        {
            IEnumerable<ShoppingCartFumigation> query = _db.ShoppingCartFumigations.Where(x => x.ApplicationUserId == id).Include(x => x.Fumigation);
            return query;
        }

        public ShoppingCartFumigation GetFirstOrDefault(Expression<Func<ShoppingCartFumigation, bool>> filter)
        {
            IQueryable<ShoppingCartFumigation> query = _db.ShoppingCartFumigations;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartFumigation shoppingCartFumigation, int count)
        {
            shoppingCartFumigation.Count += count;
            _db.SaveChanges();
            return shoppingCartFumigation.Count;
        }

        public void Remove(ShoppingCartFumigation entity)
        {
            _db.ShoppingCartFumigations.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartFumigation entity)
        {
            _db.ShoppingCartFumigations.Update(entity);
            _db.SaveChanges();
        }
    }
}

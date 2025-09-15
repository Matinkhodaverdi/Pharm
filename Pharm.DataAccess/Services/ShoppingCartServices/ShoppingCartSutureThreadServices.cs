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
    public class ShoppingCartSutureThreadServices : IShoppingCartSutureThreadServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartSutureThreadServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartSutureThread entity)
        {
            _db.ShoppingCartSutureThreads.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartSutureThread shoppingCartSutureThread, int count)
        {
            shoppingCartSutureThread.Count -= count;
            _db.SaveChanges();
            return shoppingCartSutureThread.Count;
        }

        public IEnumerable<ShoppingCartSutureThread> GetAll(string? id)
        {
            IEnumerable<ShoppingCartSutureThread> query = _db.ShoppingCartSutureThreads.Where(x => x.ApplicationUserId == id).Include(x=> x.SutureThread);
            return query;
        }

        public ShoppingCartSutureThread GetFirstOrDefault(Expression<Func<ShoppingCartSutureThread, bool>> filter)
        {
            IQueryable<ShoppingCartSutureThread> query = _db.ShoppingCartSutureThreads;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartSutureThread shoppingCartSutureThread, int count)
        {
            shoppingCartSutureThread.Count += count;
            _db.SaveChanges();
            return shoppingCartSutureThread.Count;
        }

        public void Remove(ShoppingCartSutureThread entity)
        {
            _db.ShoppingCartSutureThreads.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartSutureThread entity)
        {
            _db.ShoppingCartSutureThreads.Update(entity);
            _db.SaveChanges();
        }
    }
}

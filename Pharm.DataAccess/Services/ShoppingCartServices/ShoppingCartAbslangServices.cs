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
    public class ShoppingCartAbslangServices : IShoppingCartAbslangServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartAbslangServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartAbslang entity)
        {
            _db.ShoppingCartAbslangs.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartAbslang shoppingCartAbslang, int count)
        {
            shoppingCartAbslang.Count -= count;
            _db.SaveChanges();
            return shoppingCartAbslang.Count;
        }

        public IEnumerable<ShoppingCartAbslang> GetAll(string? id)
        {
            IEnumerable<ShoppingCartAbslang> query = _db.ShoppingCartAbslangs
                .Where(x => x.ApplicationUserId == id)
                .Include(x=> x.Abslang);
            return query;
        }

        public ShoppingCartAbslang GetFirstOrDefault(Expression<Func<ShoppingCartAbslang, bool>> filter)
        {
            IQueryable<ShoppingCartAbslang> query = _db.ShoppingCartAbslangs;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartAbslang shoppingCartAbslang, int count)
        {
            shoppingCartAbslang.Count += count;
            _db.SaveChanges();
            return shoppingCartAbslang.Count;
        }

        public void Remove(ShoppingCartAbslang entity)
        {
            _db.ShoppingCartAbslangs.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartAbslang entity)
        {
            _db.ShoppingCartAbslangs.Update(entity);
            _db.SaveChanges();
        }
    }
}

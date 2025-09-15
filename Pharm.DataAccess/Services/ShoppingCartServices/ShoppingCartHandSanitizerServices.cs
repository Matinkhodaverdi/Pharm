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
    public class ShoppingCartHandSanitizerServices : IShoppingCartHandSanitizerServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartHandSanitizerServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartHandSanitizer entity)
        {
            _db.ShoppingCartHandSanitizers.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartHandSanitizer shoppingCartHandSanitizer, int count)
        {
            shoppingCartHandSanitizer.Count -= count;
            _db.SaveChanges();
            return shoppingCartHandSanitizer.Count;
        }

        public IEnumerable<ShoppingCartHandSanitizer> GetAll(string? id)
        {
            IEnumerable<ShoppingCartHandSanitizer> query = _db.ShoppingCartHandSanitizers.Where(x => x.ApplicationUserId == id).Include(x=> x.HandSanitizer);
            return query;
        }

        public ShoppingCartHandSanitizer GetFirstOrDefault(Expression<Func<ShoppingCartHandSanitizer, bool>> filter)
        {
            IQueryable<ShoppingCartHandSanitizer> query = _db.ShoppingCartHandSanitizers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartHandSanitizer shoppingCartHandSanitizer, int count)
        {
            shoppingCartHandSanitizer.Count += count;
            _db.SaveChanges();
            return shoppingCartHandSanitizer.Count;
        }

        public void Remove(ShoppingCartHandSanitizer entity)
        {
            _db.ShoppingCartHandSanitizers.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartHandSanitizer entity)
        {
            _db.ShoppingCartHandSanitizers.Update(entity);
            _db.SaveChanges();
        }
    }
}

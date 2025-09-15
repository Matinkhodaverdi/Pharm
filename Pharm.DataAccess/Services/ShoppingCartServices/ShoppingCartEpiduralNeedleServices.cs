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
    public class ShoppingCartEpiduralNeedleServices : IShoppingCartEpiduralNeedleServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartEpiduralNeedleServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartEpiduralNeedle entity)
        {
            _db.ShoppingCartEpiduralNeedles.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle, int count)
        {
            shoppingCartEpiduralNeedle.Count -= count;
            _db.SaveChanges();
            return shoppingCartEpiduralNeedle.Count;
        }

        public IEnumerable<ShoppingCartEpiduralNeedle> GetAll(string? id)
        {
            IEnumerable<ShoppingCartEpiduralNeedle> query = _db.ShoppingCartEpiduralNeedles.Where(x => x.ApplicationUserId == id).Include(x=> x.EpiduralNeedle);
            return query;
        }

        public ShoppingCartEpiduralNeedle GetFirstOrDefault(Expression<Func<ShoppingCartEpiduralNeedle, bool>> filter)
        {
            IQueryable<ShoppingCartEpiduralNeedle> query = _db.ShoppingCartEpiduralNeedles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartEpiduralNeedle shoppingCartEpiduralNeedle, int count)
        {
            shoppingCartEpiduralNeedle.Count += count;
            _db.SaveChanges();
            return shoppingCartEpiduralNeedle.Count;
        }

        public void Remove(ShoppingCartEpiduralNeedle entity)
        {
            _db.ShoppingCartEpiduralNeedles.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartEpiduralNeedle entity)
        {
            _db.ShoppingCartEpiduralNeedles.Update(entity);
            _db.SaveChanges();
        }
    }
}

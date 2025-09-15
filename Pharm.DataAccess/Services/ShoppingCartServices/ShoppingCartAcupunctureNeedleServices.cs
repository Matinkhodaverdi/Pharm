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
    public class ShoppingCartAcupunctureNeedleServices : IShoppingCartAcupunctureNeedleServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartAcupunctureNeedleServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartAcupunctureNeedle entity)
        {
            _db.ShoppingCartAcupunctureNeedles.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle, int count)
        {
            shoppingCartAcupunctureNeedle.Count -= count;
            _db.SaveChanges();
            return shoppingCartAcupunctureNeedle.Count;
        }

        public IEnumerable<ShoppingCartAcupunctureNeedle> GetAll(string? id)
        {
            IEnumerable<ShoppingCartAcupunctureNeedle> query = _db.ShoppingCartAcupunctureNeedles.Where(x => x.ApplicationUserId == id).Include(x=> x.AcupunctureNeedle);
            return query;
        }

        public ShoppingCartAcupunctureNeedle GetFirstOrDefault(Expression<Func<ShoppingCartAcupunctureNeedle, bool>> filter)
        {
            IQueryable<ShoppingCartAcupunctureNeedle> query = _db.ShoppingCartAcupunctureNeedles;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartAcupunctureNeedle shoppingCartAcupunctureNeedle, int count)
        {
            shoppingCartAcupunctureNeedle.Count += count;
            _db.SaveChanges();
            return shoppingCartAcupunctureNeedle.Count;
        }

        public void Remove(ShoppingCartAcupunctureNeedle entity)
        {
            _db.ShoppingCartAcupunctureNeedles.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartAcupunctureNeedle entity)
        {
            _db.ShoppingCartAcupunctureNeedles.Update(entity);
            _db.SaveChanges();
        }
    }
}

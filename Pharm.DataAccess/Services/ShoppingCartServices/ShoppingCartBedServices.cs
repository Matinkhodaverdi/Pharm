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
    public class ShoppingCartBedServices : IShoppingCartBedServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartBedServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartBed entity)
        {
            _db.ShoppingCartBeds.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartBed shoppingCartBed, int count)
        {
            shoppingCartBed.Count -= count;
            _db.SaveChanges();
            return shoppingCartBed.Count;
        }

        public IEnumerable<ShoppingCartBed> GetAll(string? id)
        {
            IEnumerable<ShoppingCartBed> query = _db.ShoppingCartBeds.Where(x => x.ApplicationUserId == id).Include(x=> x.Bed);
            return query;
        }

        public ShoppingCartBed GetFirstOrDefault(Expression<Func<ShoppingCartBed, bool>> filter)
        {
            IQueryable<ShoppingCartBed> query = _db.ShoppingCartBeds;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartBed shoppingCartBed, int count)
        {
            shoppingCartBed.Count += count;
            _db.SaveChanges();
            return shoppingCartBed.Count;
        }

        public void Remove(ShoppingCartBed entity)
        {
            _db.ShoppingCartBeds.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartBed entity)
        {
            _db.ShoppingCartBeds.Update(entity);
            _db.SaveChanges();
        }
    }
}

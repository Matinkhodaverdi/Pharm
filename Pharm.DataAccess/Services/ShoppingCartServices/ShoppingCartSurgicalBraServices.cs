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
    public class ShoppingCartSurgicalBraServices : IShoppingCartSurgicalBraServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartSurgicalBraServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartSurgicalBra entity)
        {
            _db.ShoppingCartSurgicalBras.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartSurgicalBra shoppingCartSurgicalBra, int count)
        {
            shoppingCartSurgicalBra.Count -= count;
            _db.SaveChanges();
            return shoppingCartSurgicalBra.Count;
        }

        public IEnumerable<ShoppingCartSurgicalBra> GetAll(string? id)
        {
            IEnumerable<ShoppingCartSurgicalBra> query = _db.ShoppingCartSurgicalBras.Where(x => x.ApplicationUserId == id).Include(x=> x.SurgicalBra);
            return query;
        }

        public ShoppingCartSurgicalBra GetFirstOrDefault(Expression<Func<ShoppingCartSurgicalBra, bool>> filter)
        {
            IQueryable<ShoppingCartSurgicalBra> query = _db.ShoppingCartSurgicalBras;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartSurgicalBra shoppingCartSurgicalBra, int count)
        {
            shoppingCartSurgicalBra.Count += count;
            _db.SaveChanges();
            return shoppingCartSurgicalBra.Count;
        }

        public void Remove(ShoppingCartSurgicalBra entity)
        {
            _db.ShoppingCartSurgicalBras.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartSurgicalBra entity)
        {
            _db.ShoppingCartSurgicalBras.Update(entity);
            _db.SaveChanges();
        }
    }
}

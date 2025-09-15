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
    public class ShoppingCartUrostomBagServices : IShoppingCartUrostomBagServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartUrostomBagServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartUrostomBag entity)
        {
            _db.ShoppingCartUrostomBags.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartUrostomBag shoppingCartUrostomBag, int count)
        {
            shoppingCartUrostomBag.Count -= count;
            _db.SaveChanges();
            return shoppingCartUrostomBag.Count;
        }

        public IEnumerable<ShoppingCartUrostomBag> GetAll(string? id)
        {
            IEnumerable<ShoppingCartUrostomBag> query = _db.ShoppingCartUrostomBags.Where(x => x.ApplicationUserId == id).Include(x=> x.UrostomBag);
            return query;
        }

        public ShoppingCartUrostomBag GetFirstOrDefault(Expression<Func<ShoppingCartUrostomBag, bool>> filter)
        {
            IQueryable<ShoppingCartUrostomBag> query = _db.ShoppingCartUrostomBags;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartUrostomBag shoppingCartUrostomBag, int count)
        {
            shoppingCartUrostomBag.Count += count;
            _db.SaveChanges();
            return shoppingCartUrostomBag.Count;
        }

        public void Remove(ShoppingCartUrostomBag entity)
        {
            _db.ShoppingCartUrostomBags.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartUrostomBag entity)
        {
            _db.ShoppingCartUrostomBags.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartGenSurgerieServices : IShoppingCartGenSurgerieServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartGenSurgerieServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartGenSurgerie entity)
        {
            _db.shoppingCartGenSurgeries.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartGenSurgerie shoppingCartGenSurgerie, int count)
        {
            shoppingCartGenSurgerie.Count -= count;
            _db.SaveChanges();
            return shoppingCartGenSurgerie.Count;
        }

        public IEnumerable<ShoppingCartGenSurgerie> GetAll(string? id)
        {
            IEnumerable<ShoppingCartGenSurgerie> query = _db.shoppingCartGenSurgeries.Where(x => x.ApplicationUserId == id).Include(x=> x.GenSurgery);
            return query;
        }

        public ShoppingCartGenSurgerie GetFirstOrDefault(Expression<Func<ShoppingCartGenSurgerie, bool>> filter)
        {
            IQueryable<ShoppingCartGenSurgerie> query = _db.shoppingCartGenSurgeries;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartGenSurgerie shoppingCartGenSurgerie, int count)
        {
            shoppingCartGenSurgerie.Count += count;
            _db.SaveChanges();
            return shoppingCartGenSurgerie.Count;
        }

        public void Remove(ShoppingCartGenSurgerie entity)
        {
            _db.shoppingCartGenSurgeries.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartGenSurgerie entity)
        {
            _db.shoppingCartGenSurgeries.Update(entity);
            _db.SaveChanges();
        }
    }
}

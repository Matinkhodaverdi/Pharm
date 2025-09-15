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
    public class ShoppingCartOstomyPowderServices : IShoppingCartOstomyPowderServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartOstomyPowderServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartOstomyPowder entity)
        {
            _db.ShoppingCartOstomyPowders.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartOstomyPowder shoppingCartOstomyPowder, int count)
        {
            shoppingCartOstomyPowder.Count -= count;
            _db.SaveChanges();
            return shoppingCartOstomyPowder.Count;
        }

        public IEnumerable<ShoppingCartOstomyPowder> GetAll(string? id)
        {
            IEnumerable<ShoppingCartOstomyPowder> query = _db.ShoppingCartOstomyPowders.Where(x => x.ApplicationUserId == id).Include(x=> x.OstomyPowder);
            return query;
        }

        public ShoppingCartOstomyPowder GetFirstOrDefault(Expression<Func<ShoppingCartOstomyPowder, bool>> filter)
        {
            IQueryable<ShoppingCartOstomyPowder> query = _db.ShoppingCartOstomyPowders;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartOstomyPowder shoppingCartOstomyPowder, int count)
        {
            shoppingCartOstomyPowder.Count += count;
            _db.SaveChanges();
            return shoppingCartOstomyPowder.Count;
        }

        public void Remove(ShoppingCartOstomyPowder entity)
        {
            _db.ShoppingCartOstomyPowders.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartOstomyPowder entity)
        {
            _db.ShoppingCartOstomyPowders.Update(entity);
            _db.SaveChanges();
        }
    }
}

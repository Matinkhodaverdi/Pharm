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
    public class ShoppingCartEyeMollageServices : IShoppingCartEyeMollageServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartEyeMollageServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartEyeMollage entity)
        {
            _db.ShoppingCartEyeMollages.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartEyeMollage shoppingCartEyeMollage, int count)
        {
            shoppingCartEyeMollage.Count -= count;
            _db.SaveChanges();
            return shoppingCartEyeMollage.Count;
        }

        public IEnumerable<ShoppingCartEyeMollage> GetAll(string? id)
        {
            IEnumerable<ShoppingCartEyeMollage> query = _db.ShoppingCartEyeMollages.Where(x => x.ApplicationUserId == id).Include(x=> x.EyeMollage);
            return query;
        }

        public ShoppingCartEyeMollage GetFirstOrDefault(Expression<Func<ShoppingCartEyeMollage, bool>> filter)
        {
            IQueryable<ShoppingCartEyeMollage> query = _db.ShoppingCartEyeMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartEyeMollage shoppingCartEyeMollage, int count)
        {
            shoppingCartEyeMollage.Count += count;
            _db.SaveChanges();
            return shoppingCartEyeMollage.Count;
        }

        public void Remove(ShoppingCartEyeMollage entity)
        {
            _db.ShoppingCartEyeMollages.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartEyeMollage entity)
        {
            _db.ShoppingCartEyeMollages.Update(entity);
            _db.SaveChanges();
        }
    }
}

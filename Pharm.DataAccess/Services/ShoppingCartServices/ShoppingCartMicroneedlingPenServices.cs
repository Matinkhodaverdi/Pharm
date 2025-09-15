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
    public class ShoppingCartMicroneedlingPenServices : IShoppingCartMicroneedlingPenServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartMicroneedlingPenServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartMicroneedlingPen entity)
        {
            _db.ShoppingCartMicroneedlingPens.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen, int count)
        {
            shoppingCartMicroneedlingPen.Count -= count;
            _db.SaveChanges();
            return shoppingCartMicroneedlingPen.Count;
        }

        public IEnumerable<ShoppingCartMicroneedlingPen> GetAll(string? id)
        {
            IEnumerable<ShoppingCartMicroneedlingPen> query = _db.ShoppingCartMicroneedlingPens.Where(x => x.ApplicationUserId == id).Include(x=> x.MicroneedlingPen);
            return query;
        }

        public ShoppingCartMicroneedlingPen GetFirstOrDefault(Expression<Func<ShoppingCartMicroneedlingPen, bool>> filter)
        {
            IQueryable<ShoppingCartMicroneedlingPen> query = _db.ShoppingCartMicroneedlingPens;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartMicroneedlingPen shoppingCartMicroneedlingPen, int count)
        {
            shoppingCartMicroneedlingPen.Count += count;
            _db.SaveChanges();
            return shoppingCartMicroneedlingPen.Count;
        }

        public void Remove(ShoppingCartMicroneedlingPen entity)
        {
            _db.ShoppingCartMicroneedlingPens.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartMicroneedlingPen entity)
        {
            _db.ShoppingCartMicroneedlingPens.Update(entity);
            _db.SaveChanges();
        }
    }
}

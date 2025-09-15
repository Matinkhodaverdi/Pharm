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
    public class ShoppingCartMuscleMollageServices : IShoppingCartMuscleMollageServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartMuscleMollageServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartMuscleMollage entity)
        {
            _db.ShoppingCartMuscleMollages.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartMuscleMollage shoppingCartMuscleMollage, int count)
        {
            shoppingCartMuscleMollage.Count -= count;
            _db.SaveChanges();
            return shoppingCartMuscleMollage.Count;
        }

        public IEnumerable<ShoppingCartMuscleMollage> GetAll(string? id)
        {
            IEnumerable<ShoppingCartMuscleMollage> query = _db.ShoppingCartMuscleMollages.Where(x => x.ApplicationUserId == id).Include(x=> x.MuscleMollage);
            return query;
        }

        public ShoppingCartMuscleMollage GetFirstOrDefault(Expression<Func<ShoppingCartMuscleMollage, bool>> filter)
        {
            IQueryable<ShoppingCartMuscleMollage> query = _db.ShoppingCartMuscleMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartMuscleMollage shoppingCartMuscleMollage, int count)
        {
            shoppingCartMuscleMollage.Count += count;
            _db.SaveChanges();
            return shoppingCartMuscleMollage.Count;
        }

        public void Remove(ShoppingCartMuscleMollage entity)
        {
            _db.ShoppingCartMuscleMollages.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartMuscleMollage entity)
        {
            _db.ShoppingCartMuscleMollages.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartDentalMollageServices : IShoppingCartDentalMollageServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartDentalMollageServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartDentalMollage entity)
        {
            _db.ShoppingCartDentalMollages.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartDentalMollage shoppingCartDentalMollage, int count)
        {
            shoppingCartDentalMollage.Count -= count;
            _db.SaveChanges();
            return shoppingCartDentalMollage.Count;
        }

        public IEnumerable<ShoppingCartDentalMollage> GetAll(string? id)
        {
            IEnumerable<ShoppingCartDentalMollage> query = _db.ShoppingCartDentalMollages.Where(x => x.ApplicationUserId == id).Include(x=> x.DentalMollage);
            return query;
        }

        public ShoppingCartDentalMollage GetFirstOrDefault(Expression<Func<ShoppingCartDentalMollage, bool>> filter)
        {
            IQueryable<ShoppingCartDentalMollage> query = _db.ShoppingCartDentalMollages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartDentalMollage shoppingCartDentalMollage, int count)
        {
            shoppingCartDentalMollage.Count += count;
            _db.SaveChanges();
            return shoppingCartDentalMollage.Count;
        }

        public void Remove(ShoppingCartDentalMollage entity)
        {
            _db.ShoppingCartDentalMollages.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartDentalMollage entity)
        {
            _db.ShoppingCartDentalMollages.Update(entity);
            _db.SaveChanges();
        }
    }
}

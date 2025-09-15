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
    public class ShoppingCartBloodSugarServices:IShoppingCartBloodSugarServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartBloodSugarServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartBloodSugar entity)
        {
            _db.ShoppingCartBloodSugars.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartBloodSugar shoppingCartBloodSugar, int count)
        {
            shoppingCartBloodSugar.Count -= count;
            _db.SaveChanges();
            return shoppingCartBloodSugar.Count;

        }

        public IEnumerable<ShoppingCartBloodSugar> GetAll(string? id)
        {
            IEnumerable<ShoppingCartBloodSugar> query = _db.ShoppingCartBloodSugars.Where(x => x.ApplicationUserId == id).Include(x => x.BloodSugar);
            return query;
        }

        public ShoppingCartBloodSugar GetFirstOrDefault(Expression<Func<ShoppingCartBloodSugar, bool>> filter)
        {
            IQueryable<ShoppingCartBloodSugar> query = _db.ShoppingCartBloodSugars;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartBloodSugar shoppingCartBloodSugar, int count)
        {
            shoppingCartBloodSugar.Count += count;
            _db.SaveChanges();
            return shoppingCartBloodSugar.Count;
        }

        public void Remove(ShoppingCartBloodSugar entity)
        {
            _db.ShoppingCartBloodSugars.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartBloodSugar entity)
        {
            _db.ShoppingCartBloodSugars.Update(entity);
            _db.SaveChanges();
        }
    }
}

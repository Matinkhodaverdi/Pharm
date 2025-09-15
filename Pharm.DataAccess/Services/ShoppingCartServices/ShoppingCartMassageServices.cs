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
    public class ShoppingCartMassageServices : IShoppingCartMassageServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartMassageServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartMassage entity)
        {
            _db.ShoppingCartMassages.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartMassage shoppingCartMassage, int count)
        {
            shoppingCartMassage.Count -= count;
            _db.SaveChanges();
            return shoppingCartMassage.Count;
        }

        public IEnumerable<ShoppingCartMassage> GetAll(string? id)
        {
            IEnumerable<ShoppingCartMassage> query = _db.ShoppingCartMassages.Where(x => x.ApplicationUserId == id).Include(x=> x.Massage);
            return query;
        }

        public ShoppingCartMassage GetFirstOrDefault(Expression<Func<ShoppingCartMassage, bool>> filter)
        {
            IQueryable<ShoppingCartMassage> query = _db.ShoppingCartMassages;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartMassage shoppingCartMassage, int count)
        {
            shoppingCartMassage.Count += count;
            _db.SaveChanges();
            return shoppingCartMassage.Count;
        }

        public void Remove(ShoppingCartMassage entity)
        {
            _db.ShoppingCartMassages.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartMassage entity)
        {
            _db.ShoppingCartMassages.Update(entity);
            _db.SaveChanges();
        }
    }
}

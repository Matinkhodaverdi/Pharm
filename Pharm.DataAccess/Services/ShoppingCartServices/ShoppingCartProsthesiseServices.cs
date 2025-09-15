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
    public class ShoppingCartProsthesiseServices : IShoppingCartProsthesiseServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartProsthesiseServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartProsthesise entity)
        {
            _db.ShoppingCartProsthesises.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartProsthesise shoppingCartProsthesise, int count)
        {
            shoppingCartProsthesise.Count -= count;
            _db.SaveChanges();
            return shoppingCartProsthesise.Count;
        }

        public IEnumerable<ShoppingCartProsthesise> GetAll(string? id)
        {
            IEnumerable<ShoppingCartProsthesise> query = _db.ShoppingCartProsthesises.Where(x => x.ApplicationUserId == id).Include(x=> x.Prosthesis);
            return query;
        }

        public ShoppingCartProsthesise GetFirstOrDefault(Expression<Func<ShoppingCartProsthesise, bool>> filter)
        {
            IQueryable<ShoppingCartProsthesise> query = _db.ShoppingCartProsthesises;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartProsthesise shoppingCartProsthesise, int count)
        {
            shoppingCartProsthesise.Count += count;
            _db.SaveChanges();
            return shoppingCartProsthesise.Count;
        }

        public void Remove(ShoppingCartProsthesise entity)
        {
            _db.ShoppingCartProsthesises.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartProsthesise entity)
        {
            _db.ShoppingCartProsthesises.Update(entity);
            _db.SaveChanges();
        }
    }
}

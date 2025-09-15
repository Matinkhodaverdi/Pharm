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
    public class ShoppingCartPhysiotherapieservices : IShoppingCartPhysiotherapyServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartPhysiotherapieservices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartPhysiotherapy entity)
        {
            _db.ShoppingCartPhysiotherapies.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartPhysiotherapy shoppingCartPhysiotherapy, int count)
        {
            shoppingCartPhysiotherapy.Count -= count;
            _db.SaveChanges();
            return shoppingCartPhysiotherapy.Count;

        }

        public IEnumerable<ShoppingCartPhysiotherapy> GetAll(string? id)
        {
            IEnumerable<ShoppingCartPhysiotherapy> query = _db.ShoppingCartPhysiotherapies.Where(x => x.ApplicationUserId == id).Include(x => x.Physiotherapy);
            return query;
        }

        public ShoppingCartPhysiotherapy GetFirstOrDefault(Expression<Func<ShoppingCartPhysiotherapy, bool>> filter)
        {
            IQueryable<ShoppingCartPhysiotherapy> query = _db.ShoppingCartPhysiotherapies;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartPhysiotherapy shoppingCartPhysiotherapy, int count)
        {
            shoppingCartPhysiotherapy.Count += count;
            _db.SaveChanges();
            return shoppingCartPhysiotherapy.Count;
        }

        public void Remove(ShoppingCartPhysiotherapy entity)
        {
            _db.ShoppingCartPhysiotherapies.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartPhysiotherapy entity)
        {
            _db.ShoppingCartPhysiotherapies.Update(entity);
            _db.SaveChanges();
        }
    }
}

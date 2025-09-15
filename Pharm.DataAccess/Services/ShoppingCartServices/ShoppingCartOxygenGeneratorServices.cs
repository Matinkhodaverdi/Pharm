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
    public class ShoppingCartOxygenGeneratorServices : IShoppingCartOxygenGeneratorServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartOxygenGeneratorServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartOxygenGenerator entity)
        {
            _db.ShoppingCartOxygenGenerators.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartOxygenGenerator shoppingCartOxygenGenerator, int count)
        {
            shoppingCartOxygenGenerator.Count -= count;
            _db.SaveChanges();
            return shoppingCartOxygenGenerator.Count;

        }

        public IEnumerable<ShoppingCartOxygenGenerator> GetAll(string? id)
        {
            IEnumerable<ShoppingCartOxygenGenerator> query = _db.ShoppingCartOxygenGenerators.Where(x => x.ApplicationUserId == id).Include(x => x.OxygenGenerator);
            return query;
        }

        public ShoppingCartOxygenGenerator GetFirstOrDefault(Expression<Func<ShoppingCartOxygenGenerator, bool>> filter)
        {
            IQueryable<ShoppingCartOxygenGenerator> query = _db.ShoppingCartOxygenGenerators;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartOxygenGenerator shoppingCartOxygenGenerator, int count)
        {
            shoppingCartOxygenGenerator.Count += count;
            _db.SaveChanges();
            return shoppingCartOxygenGenerator.Count;
        }

        public void Remove(ShoppingCartOxygenGenerator entity)
        {
            _db.ShoppingCartOxygenGenerators.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartOxygenGenerator entity)
        {
            _db.ShoppingCartOxygenGenerators.Update(entity);
            _db.SaveChanges();
        }
    }
}

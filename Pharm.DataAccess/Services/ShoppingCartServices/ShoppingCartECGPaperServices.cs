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
    public class ShoppingCartECGPaperServices : IShoppingCartECGPaperServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartECGPaperServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartECGPaper entity)
        {
            _db.ShoppingCartECGPapers.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartECGPaper shoppingCartECGPaper, int count)
        {
            shoppingCartECGPaper.Count -= count;
            _db.SaveChanges();
            return shoppingCartECGPaper.Count;
        }

        public IEnumerable<ShoppingCartECGPaper> GetAll(string? id)
        {
            IEnumerable<ShoppingCartECGPaper> query = _db.ShoppingCartECGPapers.Where(x => x.ApplicationUserId == id).Include(x=> x.ECGPaper);
            return query;
        }

        public ShoppingCartECGPaper GetFirstOrDefault(Expression<Func<ShoppingCartECGPaper, bool>> filter)
        {
            IQueryable<ShoppingCartECGPaper> query = _db.ShoppingCartECGPapers;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartECGPaper shoppingCartECGPaper, int count)
        {
            shoppingCartECGPaper.Count += count;
            _db.SaveChanges();
            return shoppingCartECGPaper.Count;
        }

        public void Remove(ShoppingCartECGPaper entity)
        {
            _db.ShoppingCartECGPapers.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartECGPaper entity)
        {
            _db.ShoppingCartECGPapers.Update(entity);
            _db.SaveChanges();
        }
    }
}

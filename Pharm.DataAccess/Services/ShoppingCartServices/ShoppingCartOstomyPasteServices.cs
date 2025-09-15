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
    public class ShoppingCartOstomyPasteServices : IShoppingCartOstomyPasteServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartOstomyPasteServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartOstomyPaste entity)
        {
            _db.ShoppingCartOstomyPastes.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartOstomyPaste shoppingCartOstomyPaste, int count)
        {
            shoppingCartOstomyPaste.Count -= count;
            _db.SaveChanges();
            return shoppingCartOstomyPaste.Count;
        }

        public IEnumerable<ShoppingCartOstomyPaste> GetAll(string? id)
        {
            IEnumerable<ShoppingCartOstomyPaste> query = _db.ShoppingCartOstomyPastes.Where(x => x.ApplicationUserId == id).Include(x=> x.OstomyPaste);
            return query;
        }

        public ShoppingCartOstomyPaste GetFirstOrDefault(Expression<Func<ShoppingCartOstomyPaste, bool>> filter)
        {
            IQueryable<ShoppingCartOstomyPaste> query = _db.ShoppingCartOstomyPastes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartOstomyPaste shoppingCartOstomyPaste, int count)
        {
            shoppingCartOstomyPaste.Count += count;
            _db.SaveChanges();
            return shoppingCartOstomyPaste.Count;
        }

        public void Remove(ShoppingCartOstomyPaste entity)
        {
            _db.ShoppingCartOstomyPastes.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartOstomyPaste entity)
        {
            _db.ShoppingCartOstomyPastes.Update(entity);
            _db.SaveChanges();
        }
    }
}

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
    public class ShoppingCartLatexServices : IShoppingCartLatexServices
    {
        private readonly ApplicationDbContext _db;

        public ShoppingCartLatexServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ShoppingCartLatex entity)
        {
            _db.ShoppingCartLatexes.Add(entity);
            _db.SaveChanges();
        }

        public int DescrementCount(ShoppingCartLatex shoppingCartLatex, int count)
        {
            shoppingCartLatex.Count -= count;
            _db.SaveChanges();
            return shoppingCartLatex.Count;
        }

        public IEnumerable<ShoppingCartLatex> GetAll(string? id)
        {
            IEnumerable<ShoppingCartLatex> query = _db.ShoppingCartLatexes.Where(x => x.ApplicationUserId == id).Include(x=> x.Latex);
            return query;
        }

        public ShoppingCartLatex GetFirstOrDefault(Expression<Func<ShoppingCartLatex, bool>> filter)
        {
            IQueryable<ShoppingCartLatex> query = _db.ShoppingCartLatexes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public int IncrementCount(ShoppingCartLatex shoppingCartLatex, int count)
        {
            shoppingCartLatex.Count += count;
            _db.SaveChanges();
            return shoppingCartLatex.Count;
        }

        public void Remove(ShoppingCartLatex entity)
        {
            _db.ShoppingCartLatexes.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(ShoppingCartLatex entity)
        {
            _db.ShoppingCartLatexes.Update(entity);
            _db.SaveChanges();
        }
    }
}

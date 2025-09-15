using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services.CategoryServices
{

    public class ProsthesisCategoryServices : IProsthesisCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public ProsthesisCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ProsthesisCategory entity)
        {
            _db.ProsthesisCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<ProsthesisCategory> GetAll()
        {
            IEnumerable<ProsthesisCategory> query = _db.ProsthesisCategories;
            return query;
        }

        public ProsthesisCategory GetFirstOrDefault(Expression<Func<ProsthesisCategory, bool>> filter)
        {
            IQueryable<ProsthesisCategory> query = _db.ProsthesisCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(ProsthesisCategory entity)
        {
            _db.ProsthesisCategories.Remove(entity);
            _db.SaveChanges();
        }

        

        public void Update(ProsthesisCategory prosthesisCategory)
        {
            _db.ProsthesisCategories.Update(prosthesisCategory);
            _db.SaveChanges();
        }
    }
}


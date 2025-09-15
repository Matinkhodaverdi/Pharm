using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services
{

    public class ScaleCategoryServices : IScaleCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public ScaleCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ScaleCategory entity)
        {
            _db.ScaleCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<ScaleCategory> GetAll()
        {
            IEnumerable<ScaleCategory> query = _db.ScaleCategories;
            return query;
        }

        public ScaleCategory GetFirstOrDefault(Expression<Func<ScaleCategory, bool>> filter)
        {
            IQueryable<ScaleCategory> query = _db.ScaleCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(ScaleCategory entity)
        {
            _db.ScaleCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<ScaleCategory> entities)
        {
            _db.ScaleCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(ScaleCategory ScaleCategory)
        {
            _db.ScaleCategories.Update(ScaleCategory);
            _db.SaveChanges();
        }
    }
}

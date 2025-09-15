using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class OptometryCategoryServices : IOptometryCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public OptometryCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OptometryCategory entity)
        {
            _db.OptometryCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<OptometryCategory> GetAll()
        {
            IEnumerable<OptometryCategory> query = _db.OptometryCategories;
            return query;
        }

        public OptometryCategory GetFirstOrDefault(Expression<Func<OptometryCategory, bool>> filter)
        {
            IQueryable<OptometryCategory> query = _db.OptometryCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OptometryCategory entity)
        {
            _db.OptometryCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<OptometryCategory> entities)
        {
            _db.OptometryCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(OptometryCategory optometryCategory)
        {
            _db.OptometryCategories.Update(optometryCategory);
            _db.SaveChanges();
        }
    }
}

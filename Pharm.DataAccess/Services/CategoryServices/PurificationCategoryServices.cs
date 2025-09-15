using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class PurificationCategoryServices : IPurificationCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public PurificationCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PurificationCategory entity)
        {
            _db.PurificationCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<PurificationCategory> GetAll()
        {
            IEnumerable<PurificationCategory> query = _db.PurificationCategories;
            return query;
        }

        public PurificationCategory GetFirstOrDefault(Expression<Func<PurificationCategory, bool>> filter)
        {
            IQueryable<PurificationCategory> query = _db.PurificationCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PurificationCategory entity)
        {
            _db.PurificationCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<PurificationCategory> entities)
        {
            _db.PurificationCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(PurificationCategory purificationCategory)
        {
            _db.PurificationCategories.Update(purificationCategory);
            _db.SaveChanges();
        }
    }
}

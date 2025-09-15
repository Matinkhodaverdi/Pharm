using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class BloodSugarCategoryServices : IBloodSugarCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public BloodSugarCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(BloodSugarCategory entity)
        {
            _db.BloodSugarCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<BloodSugarCategory> GetAll()
        {
            IEnumerable<BloodSugarCategory> query = _db.BloodSugarCategories;
            return query;
        }

        public BloodSugarCategory GetFirstOrDefault(Expression<Func<BloodSugarCategory, bool>> filter)
        {
            IQueryable<BloodSugarCategory> query = _db.BloodSugarCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(BloodSugarCategory entity)
        {
            _db.BloodSugarCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<BloodSugarCategory> entities)
        {
            _db.BloodSugarCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(BloodSugarCategory BloodSugarCategory)
        {
            _db.BloodSugarCategories.Update(BloodSugarCategory);
            _db.SaveChanges();
        }
    }
}

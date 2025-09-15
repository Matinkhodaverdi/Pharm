using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class PressureCategoryServices : IPressureCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public PressureCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PressureCategory entity)
        {
            _db.PressureCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<PressureCategory> GetAll()
        {
            IEnumerable<PressureCategory> query = _db.PressureCategories;
            return query;
        }

        public PressureCategory GetFirstOrDefault(Expression<Func<PressureCategory, bool>> filter)
        {
            IQueryable<PressureCategory> query = _db.PressureCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PressureCategory entity)
        {
            _db.PressureCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<PressureCategory> entities)
        {
            _db.PressureCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(PressureCategory pressureCategory)
        {
            _db.PressureCategories.Update(pressureCategory);
            _db.SaveChanges();
        }
    }
}

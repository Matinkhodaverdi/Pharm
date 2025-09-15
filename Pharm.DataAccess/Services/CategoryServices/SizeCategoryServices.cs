using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class SizeCategoryServices : ISizeCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public SizeCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(SizeCategory entity)
        {
            _db.SizeCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<SizeCategory> GetAll()
        {
            IEnumerable<SizeCategory> query = _db.SizeCategories;
            return query;
        }

        public SizeCategory GetFirstOrDefault(Expression<Func<SizeCategory, bool>> filter)
        {
            IQueryable<SizeCategory> query = _db.SizeCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SizeCategory entity)
        {
            _db.SizeCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<SizeCategory> entities)
        {
            _db.SizeCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(SizeCategory sizeCategory)
        {
            _db.SizeCategories.Update(sizeCategory);
            _db.SaveChanges();
        }
    }
}

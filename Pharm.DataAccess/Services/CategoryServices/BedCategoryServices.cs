using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class BedCategoryServices : IBedCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public BedCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(BedCategory entity)
        {
            _db.BedCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<BedCategory> GetAll()
        {
            IEnumerable<BedCategory> query = _db.BedCategories;
            return query;
        }

        public BedCategory GetFirstOrDefault(Expression<Func<BedCategory, bool>> filter)
        {
            IQueryable<BedCategory> query = _db.BedCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(BedCategory entity)
        {
            _db.BedCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<BedCategory> entities)
        {
            _db.BedCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(BedCategory bedCategory)
        {
            _db.BedCategories.Update(bedCategory);
            _db.SaveChanges();
        }
    }
}

using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class LiftCategoryServices : ILiftCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public LiftCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(LiftCategory entity)
        {
            _db.LiftCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<LiftCategory> GetAll()
        {
            IEnumerable<LiftCategory> query = _db.LiftCategories;
            return query;
        }

        public LiftCategory GetFirstOrDefault(Expression<Func<LiftCategory, bool>> filter)
        {
            IQueryable<LiftCategory> query = _db.LiftCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(LiftCategory entity)
        {
            _db.LiftCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<LiftCategory> entities)
        {
            _db.LiftCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(LiftCategory liftCategory)
        {
            _db.LiftCategories.Update(liftCategory);
            _db.SaveChanges();
        }
    }
}

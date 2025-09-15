using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class TrolleyCategoryServices : ITrolleyCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public TrolleyCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(TrolleyCategory entity)
        {
            _db.TrolleyCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<TrolleyCategory> GetAll()
        {
            IEnumerable<TrolleyCategory> query = _db.TrolleyCategories;
            return query;
        }

        public TrolleyCategory GetFirstOrDefault(Expression<Func<TrolleyCategory, bool>> filter)
        {
            IQueryable<TrolleyCategory> query = _db.TrolleyCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(TrolleyCategory entity)
        {
            _db.TrolleyCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<TrolleyCategory> entities)
        {
            _db.TrolleyCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(TrolleyCategory trolleyCategory)
        {
            _db.TrolleyCategories.Update(trolleyCategory);
            _db.SaveChanges();
        }
    }
}

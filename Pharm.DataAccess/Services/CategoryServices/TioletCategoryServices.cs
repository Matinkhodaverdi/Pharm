using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class TioletCategoryServices : ITioletCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public TioletCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(TioletCategory entity)
        {
            _db.TioletCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<TioletCategory> GetAll()
        {
            IEnumerable<TioletCategory> query = _db.TioletCategories;
            return query;
        }

        public TioletCategory GetFirstOrDefault(Expression<Func<TioletCategory, bool>> filter)
        {
            IQueryable<TioletCategory> query = _db.TioletCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(TioletCategory entity)
        {
            _db.TioletCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<TioletCategory> entities)
        {
            _db.TioletCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(TioletCategory tioletCategory)
        {
            _db.TioletCategories.Update(tioletCategory);
            _db.SaveChanges();
        }
    }
}

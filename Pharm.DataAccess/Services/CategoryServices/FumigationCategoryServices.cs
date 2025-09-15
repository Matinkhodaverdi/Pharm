using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class FumigationCategoryServices : IFumigationCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public FumigationCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(FumigationCategory entity)
        {
            _db.FumigationCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<FumigationCategory> GetAll()
        {
            IEnumerable<FumigationCategory> query = _db.FumigationCategories;
            return query;
        }

        public FumigationCategory GetFirstOrDefault(Expression<Func<FumigationCategory, bool>> filter)
        {
            IQueryable<FumigationCategory> query = _db.FumigationCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(FumigationCategory entity)
        {
            _db.FumigationCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<FumigationCategory> entities)
        {
            _db.FumigationCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(FumigationCategory FumigationCategory)
        {
            _db.FumigationCategories.Update(FumigationCategory);
            _db.SaveChanges();
        }
    }
}

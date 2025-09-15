using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class MollageCategoryServices : IMollageCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public MollageCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(MollageCategory entity)
        {
            _db.MollageCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<MollageCategory> GetAll()
        {
            IEnumerable<MollageCategory> query = _db.MollageCategories;
            return query;
        }

        public MollageCategory GetFirstOrDefault(Expression<Func<MollageCategory, bool>> filter)
        {
            IQueryable<MollageCategory> query = _db.MollageCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(MollageCategory entity)
        {
            _db.MollageCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<MollageCategory> entities)
        {
            _db.MollageCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(MollageCategory mollageCategory)
        {
            _db.MollageCategories.Update(mollageCategory);
            _db.SaveChanges();
        }
    }
}

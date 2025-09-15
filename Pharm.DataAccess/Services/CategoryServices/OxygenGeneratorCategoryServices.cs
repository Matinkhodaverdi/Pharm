using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class OxygenGeneratorCategoryServices : IOxygenGeneratorCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public OxygenGeneratorCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OxygenGeneratorCategory entity)
        {
            _db.oxygenGeneratorCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<OxygenGeneratorCategory> GetAll()
        {
            IEnumerable<OxygenGeneratorCategory> query = _db.oxygenGeneratorCategories;
            return query;
        }

        public OxygenGeneratorCategory GetFirstOrDefault(Expression<Func<OxygenGeneratorCategory, bool>> filter)
        {
            IQueryable<OxygenGeneratorCategory> query = _db.oxygenGeneratorCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OxygenGeneratorCategory entity)
        {
            _db.oxygenGeneratorCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<OxygenGeneratorCategory> entities)
        {
            _db.oxygenGeneratorCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(OxygenGeneratorCategory oxygenGeneratorCategory)
        {
            _db.oxygenGeneratorCategories.Update(oxygenGeneratorCategory);
            _db.SaveChanges();
        }
    }
}

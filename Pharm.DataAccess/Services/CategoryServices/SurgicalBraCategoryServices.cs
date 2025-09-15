using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class SurgicalBraCategoryServices : ISurgicalBraCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public SurgicalBraCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(SurgicalBraCategory entity)
        {
            _db.SurgicalBraCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<SurgicalBraCategory> GetAll()
        {
            IEnumerable<SurgicalBraCategory> query = _db.SurgicalBraCategories;
            return query;
        }

        public SurgicalBraCategory GetFirstOrDefault(Expression<Func<SurgicalBraCategory, bool>> filter)
        {
            IQueryable<SurgicalBraCategory> query = _db.SurgicalBraCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(SurgicalBraCategory entity)
        {
            _db.SurgicalBraCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<SurgicalBraCategory> entities)
        {
            _db.SurgicalBraCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(SurgicalBraCategory surgicalBraCategory)
        {
            _db.SurgicalBraCategories.Update(surgicalBraCategory);
            _db.SaveChanges();
        }
    }
}

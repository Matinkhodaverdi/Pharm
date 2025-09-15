using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class OstomyPowderSizeServices : IOstomyPowderSizeServices
    {
        private readonly ApplicationDbContext _db;

        public OstomyPowderSizeServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OstomyPowderSize entity)
        {
            _db.OstomyPowderSizes.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<OstomyPowderSize> GetAll()
        {
            IEnumerable<OstomyPowderSize> query = _db.OstomyPowderSizes;
            return query;
        }

        public OstomyPowderSize GetFirstOrDefault(Expression<Func<OstomyPowderSize, bool>> filter)
        {
            IQueryable<OstomyPowderSize> query = _db.OstomyPowderSizes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OstomyPowderSize entity)
        {
            _db.OstomyPowderSizes.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<OstomyPowderSize> entities)
        {
            _db.OstomyPowderSizes.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(OstomyPowderSize ostomyPowderSize)
        {
            _db.OstomyPowderSizes.Update(ostomyPowderSize);
            _db.SaveChanges();
        }
    }
}

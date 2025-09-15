using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class EpiduralNeedleSizeServices : IEpiduralNeedleSizeServices
    {
        private readonly ApplicationDbContext _db;

        public EpiduralNeedleSizeServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(EpiduralNeedleSize entity)
        {
            _db.EpiduralNeedleSizes.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<EpiduralNeedleSize> GetAll()
        {
            IEnumerable<EpiduralNeedleSize> query = _db.EpiduralNeedleSizes;
            return query;
        }

        public EpiduralNeedleSize GetFirstOrDefault(Expression<Func<EpiduralNeedleSize, bool>> filter)
        {
            IQueryable<EpiduralNeedleSize> query = _db.EpiduralNeedleSizes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(EpiduralNeedleSize entity)
        {
            _db.EpiduralNeedleSizes.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<EpiduralNeedleSize> entities)
        {
            _db.EpiduralNeedleSizes.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(EpiduralNeedleSize epiduralNeedleSize)
        {
            _db.EpiduralNeedleSizes.Update(epiduralNeedleSize);
            _db.SaveChanges();
        }
    }
}

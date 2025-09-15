using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class GlovesSizeServices : IGlovesSizeServices
    {
        private readonly ApplicationDbContext _db;

        public GlovesSizeServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(GlovesSize entity)
        {
            _db.GlovesSizes.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<GlovesSize> GetAll()
        {
            IEnumerable<GlovesSize> query = _db.GlovesSizes;
            return query;
        }

        public GlovesSize GetFirstOrDefault(Expression<Func<GlovesSize, bool>> filter)
        {
            IQueryable<GlovesSize> query = _db.GlovesSizes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(GlovesSize entity)
        {
            _db.GlovesSizes.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<GlovesSize> entities)
        {
            _db.GlovesSizes.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(GlovesSize glovesSize)
        {
            _db.GlovesSizes.Update(glovesSize);
            _db.SaveChanges();
        }
    }
}

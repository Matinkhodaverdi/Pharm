using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class UrostomBagSizeServices : IUrostomBagSizeServices
    {
        private readonly ApplicationDbContext _db;

        public UrostomBagSizeServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(UrostomBagSize entity)
        {
            _db.UrostomBagSizes.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<UrostomBagSize> GetAll()
        {
            IEnumerable<UrostomBagSize> query = _db.UrostomBagSizes;
            return query;
        }

        public UrostomBagSize GetFirstOrDefault(Expression<Func<UrostomBagSize, bool>> filter)
        {
            IQueryable<UrostomBagSize> query = _db.UrostomBagSizes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(UrostomBagSize entity)
        {
            _db.UrostomBagSizes.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<UrostomBagSize> entities)
        {
            _db.UrostomBagSizes.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(UrostomBagSize urostomBagSize)
        {
            _db.UrostomBagSizes.Update(urostomBagSize);
            _db.SaveChanges();
        }
    }
}

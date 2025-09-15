using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class AbslangTypeServices : IAbslangTypeServices
    {
        private readonly ApplicationDbContext _db;

        public AbslangTypeServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(AbslangType entity)
        {
            _db.AbslangTypes.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<AbslangType> GetAll()
        {
            IEnumerable<AbslangType> query = _db.AbslangTypes;
            return query;
        }

        public AbslangType GetFirstOrDefault(Expression<Func<AbslangType, bool>> filter)
        {
            IQueryable<AbslangType> query = _db.AbslangTypes;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(AbslangType entity)
        {
            _db.AbslangTypes.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<AbslangType> entities)
        {
            _db.AbslangTypes.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(AbslangType abslangType)
        {
            _db.AbslangTypes.Update(abslangType);
            _db.SaveChanges();
        }
    }
}

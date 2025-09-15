using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class PhysiotherapyCategoryServices : IPhysiotherapyCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public PhysiotherapyCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(PhysiotherapyCategory entity)
        {
            _db.PhysiotherapyCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<PhysiotherapyCategory> GetAll()
        {
            IEnumerable<PhysiotherapyCategory> query = _db.PhysiotherapyCategories;
            return query;
        }

        public PhysiotherapyCategory GetFirstOrDefault(Expression<Func<PhysiotherapyCategory, bool>> filter)
        {
            IQueryable<PhysiotherapyCategory> query = _db.PhysiotherapyCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(PhysiotherapyCategory entity)
        {
            _db.PhysiotherapyCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<PhysiotherapyCategory> entities)
        {
            _db.PhysiotherapyCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(PhysiotherapyCategory physiotherapyCategory)
        {
            _db.PhysiotherapyCategories.Update(physiotherapyCategory);
            _db.SaveChanges();
        }
    }
}

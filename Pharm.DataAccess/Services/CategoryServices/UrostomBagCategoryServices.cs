using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class UrostomBagCategoryServices : IUrostomBagCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public UrostomBagCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(UrostomBagCategory entity)
        {
            _db.UrostomBagCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<UrostomBagCategory> GetAll()
        {
            IEnumerable<UrostomBagCategory> query = _db.UrostomBagCategories;
            return query;
        }

        public UrostomBagCategory GetFirstOrDefault(Expression<Func<UrostomBagCategory, bool>> filter)
        {
            IQueryable<UrostomBagCategory> query = _db.UrostomBagCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(UrostomBagCategory entity)
        {
            _db.UrostomBagCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<UrostomBagCategory> entities)
        {
            _db.UrostomBagCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(UrostomBagCategory urostomBagCategory)
        {
            _db.UrostomBagCategories.Update(urostomBagCategory);
            _db.SaveChanges();
        }
    }
}

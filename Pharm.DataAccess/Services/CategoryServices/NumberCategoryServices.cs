using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class NumberCategoryServices : INumberCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public NumberCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(NumberCategory entity)
        {
            _db.NumberCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<NumberCategory> GetAll()
        {
            IEnumerable<NumberCategory> query = _db.NumberCategories;
            return query;
        }

        public NumberCategory GetFirstOrDefault(Expression<Func<NumberCategory, bool>> filter)
        {
            IQueryable<NumberCategory> query = _db.NumberCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(NumberCategory entity)
        {
            _db.NumberCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<NumberCategory> entities)
        {
            _db.NumberCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(NumberCategory numberCategory)
        {
            _db.NumberCategories.Update(numberCategory);
            _db.SaveChanges();
        }
    }
}

using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class WheelchairCategorieservices : IWheelchairCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public WheelchairCategorieservices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(WheelchairCategory entity)
        {
            _db.WheelchairCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<WheelchairCategory> GetAll()
        {
            IEnumerable<WheelchairCategory> query = _db.WheelchairCategories;
            return query;
        }

        public WheelchairCategory GetFirstOrDefault(Expression<Func<WheelchairCategory, bool>> filter)
        {
            IQueryable<WheelchairCategory> query = _db.WheelchairCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(WheelchairCategory entity)
        {
            _db.WheelchairCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<WheelchairCategory> entities)
        {
            _db.WheelchairCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(WheelchairCategory WheelchairCategory)
        {
            _db.WheelchairCategories.Update(WheelchairCategory);
            _db.SaveChanges();
        }
    }
}

using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{
    public class MassageCategoryServices : IMassageCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public MassageCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(MassageCategory entity)
        {
            _db.MassageCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<MassageCategory> GetAll()
        {
            IEnumerable<MassageCategory> query = _db.MassageCategories;
            return query;
        }

        public MassageCategory GetFirstOrDefault(Expression<Func<MassageCategory, bool>> filter)
        {
            IQueryable<MassageCategory> query = _db.MassageCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(MassageCategory entity)
        {
            _db.MassageCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void Update(MassageCategory massageCategory)
        {
            _db.MassageCategories.Update(massageCategory);
            _db.SaveChanges();
        }
    }
}


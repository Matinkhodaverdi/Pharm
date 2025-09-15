using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class CountryCategoryServices : ICountryCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public CountryCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(CountryCategory entity)
        {
            _db.CountryCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<CountryCategory> GetAll()
        {
            IEnumerable<CountryCategory> query = _db.CountryCategories;
            return query;
        }

        public CountryCategory GetFirstOrDefault(Expression<Func<CountryCategory, bool>> filter)
        {
            IQueryable<CountryCategory> query = _db.CountryCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(CountryCategory entity)
        {
            _db.CountryCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<CountryCategory> entities)
        {
            _db.CountryCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(CountryCategory countryCategory)
        {
            _db.CountryCategories.Update(countryCategory);
            _db.SaveChanges();
        }
    }
}

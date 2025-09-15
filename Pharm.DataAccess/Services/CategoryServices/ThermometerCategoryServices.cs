using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services
{

    public class ThermometerCategoryServices : IThermometerCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public ThermometerCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ThermometerCategory entity)
        {
            _db.ThermometerCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<ThermometerCategory> GetAll()
        {
            IEnumerable<ThermometerCategory> query = _db.ThermometerCategories;
            return query;
        }

        public ThermometerCategory GetFirstOrDefault(Expression<Func<ThermometerCategory, bool>> filter)
        {
            IQueryable<ThermometerCategory> query = _db.ThermometerCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(ThermometerCategory entity)
        {
            _db.ThermometerCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<ThermometerCategory> entities)
        {
            _db.ThermometerCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(ThermometerCategory thermometerCategory)
        {
            _db.ThermometerCategories.Update(thermometerCategory);
            _db.SaveChanges();
        }
    }
}

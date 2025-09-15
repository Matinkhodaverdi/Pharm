using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class OstomyCategoryServices : IOstomyCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public OstomyCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(OstomyPasteCategory entity)
        {
            _db.OstomyPasteCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<OstomyPasteCategory> GetAll()
        {
            IEnumerable<OstomyPasteCategory> query = _db.OstomyPasteCategories;
            return query;
        }

        public OstomyPasteCategory GetFirstOrDefault(Expression<Func<OstomyPasteCategory, bool>> filter)
        {
            IQueryable<OstomyPasteCategory> query = _db.OstomyPasteCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(OstomyPasteCategory entity)
        {
            _db.OstomyPasteCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<OstomyPasteCategory> entities)
        {
            _db.OstomyPasteCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(OstomyPasteCategory ostomyPasteCategory)
        {
            _db.OstomyPasteCategories.Update(ostomyPasteCategory);
            _db.SaveChanges();
        }
    }
}

using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class LatexCategoryServices : ILatexCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public LatexCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(LatexCategory entity)
        {
            _db.LatexCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<LatexCategory> GetAll()
        {
            IEnumerable<LatexCategory> query = _db.LatexCategories;
            return query;
        }

        public LatexCategory GetFirstOrDefault(Expression<Func<LatexCategory, bool>> filter)
        {
            IQueryable<LatexCategory> query = _db.LatexCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(LatexCategory entity)
        {
            _db.LatexCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<LatexCategory> entities)
        {
            _db.LatexCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(LatexCategory latexCategory)
        {
            _db.LatexCategories.Update(latexCategory);
            _db.SaveChanges();
        }
    }
}

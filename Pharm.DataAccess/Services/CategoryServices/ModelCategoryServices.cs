using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class ModelCategoryServices : IModelCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public ModelCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(ModelCategory entity)
        {
            _db.ModelCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<ModelCategory> GetAll()
        {
            IEnumerable<ModelCategory> query = _db.ModelCategories;
            return query;
        }

        public ModelCategory GetFirstOrDefault(Expression<Func<ModelCategory, bool>> filter)
        {
            IQueryable<ModelCategory> query = _db.ModelCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(ModelCategory entity)
        {
            _db.ModelCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<ModelCategory> entities)
        {
            _db.ModelCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(ModelCategory modelCategory)
        {
            _db.ModelCategories.Update(modelCategory);
            _db.SaveChanges();
        }
    }
}

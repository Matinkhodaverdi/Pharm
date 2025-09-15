using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Services
{

    public class TypeCategoryServices : ITypeCategoryServices
    {
        private readonly ApplicationDbContext _db;

        public TypeCategoryServices(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Add(TypeCategory entity)
        {
            _db.TypeCategories.Add(entity);
            _db.SaveChanges();
        }

        public IEnumerable<TypeCategory> GetAll()
        {
            IEnumerable<TypeCategory> query = _db.TypeCategories;
            return query;
        }

        public TypeCategory GetFirstOrDefault(Expression<Func<TypeCategory, bool>> filter)
        {
            IQueryable<TypeCategory> query = _db.TypeCategories;
            query = query.Where(filter);
            return query.FirstOrDefault();
        }

        public void Remove(TypeCategory entity)
        {
            _db.TypeCategories.Remove(entity);
            _db.SaveChanges();
        }

        public void RemoveRange(IEnumerable<TypeCategory> entities)
        {
            _db.TypeCategories.RemoveRange(entities);
            _db.SaveChanges();
        }

        public void Update(TypeCategory typeCategory)
        {
            _db.TypeCategories.Update(typeCategory);
            _db.SaveChanges();
        }
    }
}

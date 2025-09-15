using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ITypeCategoryServices
    {
        public void Add(TypeCategory entity);
        public IEnumerable<TypeCategory> GetAll();
        public TypeCategory GetFirstOrDefault(Expression<Func<TypeCategory, bool>> filter);
        public void Update(TypeCategory typeCategory);
        public void Remove(TypeCategory entity);
        public void RemoveRange(IEnumerable<TypeCategory> entities);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IModelCategoryServices
    {
        public void Add(ModelCategory entity);
        public IEnumerable<ModelCategory> GetAll();
        public ModelCategory GetFirstOrDefault(Expression<Func<ModelCategory, bool>> filter);
        public void Update(ModelCategory modelCategory);
        public void Remove(ModelCategory entity);
        public void RemoveRange(IEnumerable<ModelCategory> entities);
    }
}

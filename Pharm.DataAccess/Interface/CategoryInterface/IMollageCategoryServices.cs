using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IMollageCategoryServices
    {
        public void Add(MollageCategory entity);
        public IEnumerable<MollageCategory> GetAll();
        public MollageCategory GetFirstOrDefault(Expression<Func<MollageCategory, bool>> filter);
        public void Update(MollageCategory mollageCategory);
        public void Remove(MollageCategory entity);
        public void RemoveRange(IEnumerable<MollageCategory> entities);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IPurificationCategoryServices
    {
        public void Add(PurificationCategory entity);
        public IEnumerable<PurificationCategory> GetAll();
        public PurificationCategory GetFirstOrDefault(Expression<Func<PurificationCategory, bool>> filter);
        public void Update(PurificationCategory purificationCategory);
        public void Remove(PurificationCategory entity);
        public void RemoveRange(IEnumerable<PurificationCategory> entities);
    }
}

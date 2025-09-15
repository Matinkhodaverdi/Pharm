using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IBedCategoryServices
    {
        public void Add(BedCategory entity);
        public IEnumerable<BedCategory> GetAll();
        public BedCategory GetFirstOrDefault(Expression<Func<BedCategory, bool>> filter);
        public void Update(BedCategory bedCategory);
        public void Remove(BedCategory entity);
        public void RemoveRange(IEnumerable<BedCategory> entities);
    }
}

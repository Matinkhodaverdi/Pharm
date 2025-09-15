using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ISizeCategoryServices
    {
        public void Add(SizeCategory entity);
        public IEnumerable<SizeCategory> GetAll();
        public SizeCategory GetFirstOrDefault(Expression<Func<SizeCategory, bool>> filter);
        public void Update(SizeCategory sizeCategory);
        public void Remove(SizeCategory entity);
        public void RemoveRange(IEnumerable<SizeCategory> entities);
    }
}

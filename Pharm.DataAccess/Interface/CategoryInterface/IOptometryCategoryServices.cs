using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IOptometryCategoryServices
    {
        public void Add(OptometryCategory entity);
        public IEnumerable<OptometryCategory> GetAll();
        public OptometryCategory GetFirstOrDefault(Expression<Func<OptometryCategory, bool>> filter);
        public void Update(OptometryCategory optometryCategory);
        public void Remove(OptometryCategory entity);
        public void RemoveRange(IEnumerable<OptometryCategory> entities);
    }
}

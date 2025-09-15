using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IPressureCategoryServices
    {
        public void Add(PressureCategory entity);
        public IEnumerable<PressureCategory> GetAll();
        public PressureCategory GetFirstOrDefault(Expression<Func<PressureCategory, bool>> filter);
        public void Update(PressureCategory pressureCategory);
        public void Remove(PressureCategory entity);
        public void RemoveRange(IEnumerable<PressureCategory> entities);
    }
}

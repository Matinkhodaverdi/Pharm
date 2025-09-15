using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IBloodSugarCategoryServices
    {
        public void Add(BloodSugarCategory entity);
        public IEnumerable<BloodSugarCategory> GetAll();
        public BloodSugarCategory GetFirstOrDefault(Expression<Func<BloodSugarCategory, bool>> filter);
        public void Update(BloodSugarCategory bloodSugarCategory);
        public void Remove(BloodSugarCategory entity);
        public void RemoveRange(IEnumerable<BloodSugarCategory> entities);
    }
}

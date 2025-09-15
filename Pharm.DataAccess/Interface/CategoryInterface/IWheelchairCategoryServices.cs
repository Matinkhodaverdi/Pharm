using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IWheelchairCategoryServices
    {
        public void Add(WheelchairCategory entity);
        public IEnumerable<WheelchairCategory> GetAll();
        public WheelchairCategory GetFirstOrDefault(Expression<Func<WheelchairCategory, bool>> filter);
        public void Update(WheelchairCategory wheelchairCategory);
        public void Remove(WheelchairCategory entity);
        public void RemoveRange(IEnumerable<WheelchairCategory> entities);
    }
}

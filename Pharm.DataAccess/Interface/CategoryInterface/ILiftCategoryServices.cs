using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ILiftCategoryServices
    {
        public void Add(LiftCategory entity);
        public IEnumerable<LiftCategory> GetAll();
        public LiftCategory GetFirstOrDefault(Expression<Func<LiftCategory, bool>> filter);
        public void Update(LiftCategory liftCategory);
        public void Remove(LiftCategory entity);
        public void RemoveRange(IEnumerable<LiftCategory> entities);
    }
}

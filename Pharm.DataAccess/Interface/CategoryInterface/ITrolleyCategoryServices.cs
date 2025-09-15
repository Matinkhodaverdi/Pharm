using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ITrolleyCategoryServices
    {
        public void Add(TrolleyCategory entity);
        public IEnumerable<TrolleyCategory> GetAll();
        public TrolleyCategory GetFirstOrDefault(Expression<Func<TrolleyCategory, bool>> filter);
        public void Update(TrolleyCategory trolleyCategory);
        public void Remove(TrolleyCategory entity);
        public void RemoveRange(IEnumerable<TrolleyCategory> entities);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ITioletCategoryServices
    {
        public void Add(TioletCategory entity);
        public IEnumerable<TioletCategory> GetAll();
        public TioletCategory GetFirstOrDefault(Expression<Func<TioletCategory, bool>> filter);
        public void Update(TioletCategory tioletCategory);
        public void Remove(TioletCategory entity);
        public void RemoveRange(IEnumerable<TioletCategory> entities);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface INumberCategoryServices
    {
        public void Add(NumberCategory entity);
        public IEnumerable<NumberCategory> GetAll();
        public NumberCategory GetFirstOrDefault(Expression<Func<NumberCategory, bool>> filter);
        public void Update(NumberCategory numberCategory);
        public void Remove(NumberCategory entity);
        public void RemoveRange(IEnumerable<NumberCategory> entities);
    }
}

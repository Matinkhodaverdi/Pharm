using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IUrostomBagCategoryServices
    {
        public void Add(UrostomBagCategory entity);
        public IEnumerable<UrostomBagCategory> GetAll();
        public UrostomBagCategory GetFirstOrDefault(Expression<Func<UrostomBagCategory, bool>> filter);
        public void Update(UrostomBagCategory urostomBagCategory);
        public void Remove(UrostomBagCategory entity);
        public void RemoveRange(IEnumerable<UrostomBagCategory> entities);
    }
}

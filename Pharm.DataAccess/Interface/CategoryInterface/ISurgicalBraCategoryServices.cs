using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ISurgicalBraCategoryServices
    {
        public void Add(SurgicalBraCategory entity);
        public IEnumerable<SurgicalBraCategory> GetAll();
        public SurgicalBraCategory GetFirstOrDefault(Expression<Func<SurgicalBraCategory, bool>> filter);
        public void Update(SurgicalBraCategory surgicalBraCategory);
        public void Remove(SurgicalBraCategory entity);
        public void RemoveRange(IEnumerable<SurgicalBraCategory> entities);
    }
}

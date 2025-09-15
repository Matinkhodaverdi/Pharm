using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IOxygenGeneratorCategoryServices
    {
        public void Add(OxygenGeneratorCategory entity);
        public IEnumerable<OxygenGeneratorCategory> GetAll();
        public OxygenGeneratorCategory GetFirstOrDefault(Expression<Func<OxygenGeneratorCategory, bool>> filter);
        public void Update(OxygenGeneratorCategory oxygenGeneratorCategory);
        public void Remove(OxygenGeneratorCategory entity);
        public void RemoveRange(IEnumerable<OxygenGeneratorCategory> entities);
    }
}

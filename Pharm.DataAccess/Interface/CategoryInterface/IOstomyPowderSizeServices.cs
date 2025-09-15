using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IOstomyPowderSizeServices
    {
        public void Add(OstomyPowderSize entity);
        public IEnumerable<OstomyPowderSize> GetAll();
        public OstomyPowderSize GetFirstOrDefault(Expression<Func<OstomyPowderSize, bool>> filter);
        public void Update(OstomyPowderSize ostomyPowderSize);
        public void Remove(OstomyPowderSize entity);
        public void RemoveRange(IEnumerable<OstomyPowderSize> entities);
    }
}

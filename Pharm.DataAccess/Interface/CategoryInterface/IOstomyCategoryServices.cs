using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IOstomyCategoryServices
    {
        public void Add(OstomyPasteCategory entity);
        public IEnumerable<OstomyPasteCategory> GetAll();
        public OstomyPasteCategory GetFirstOrDefault(Expression<Func<OstomyPasteCategory, bool>> filter);
        public void Update(OstomyPasteCategory ostomyPasteCategory);
        public void Remove(OstomyPasteCategory entity);
        public void RemoveRange(IEnumerable<OstomyPasteCategory> entities);
    }
}

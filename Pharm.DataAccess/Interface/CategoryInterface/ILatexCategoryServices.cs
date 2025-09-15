using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ILatexCategoryServices
    {
        public void Add(LatexCategory entity);
        public IEnumerable<LatexCategory> GetAll();
        public LatexCategory GetFirstOrDefault(Expression<Func<LatexCategory, bool>> filter);
        public void Update(LatexCategory latexCategory);
        public void Remove(LatexCategory entity);
        public void RemoveRange(IEnumerable<LatexCategory> entities);
    }
}

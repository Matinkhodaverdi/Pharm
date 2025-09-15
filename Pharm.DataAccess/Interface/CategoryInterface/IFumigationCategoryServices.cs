using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IFumigationCategoryServices
    {
        public void Add(FumigationCategory entity);
        public IEnumerable<FumigationCategory> GetAll();
        public FumigationCategory GetFirstOrDefault(Expression<Func<FumigationCategory, bool>> filter);
        public void Remove(FumigationCategory entity);
        public void Update(FumigationCategory fumigationCategory);
    }
}

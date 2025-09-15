using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IPaperDimensionServices
    {
        public void Add(PaperDimensionVM entity);
        public IEnumerable<PaperDimension> GetAll();
        public PaperDimension GetFirstOrDefault(Expression<Func<PaperDimension, bool>> filter);
        public void Update(PaperDimension paperDimension);
        public void Remove(PaperDimension entity);
        public void RemoveRange(IEnumerable<PaperDimension> entities);
    }
}

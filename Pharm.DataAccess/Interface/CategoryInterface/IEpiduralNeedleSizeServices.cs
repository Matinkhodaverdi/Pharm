using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IEpiduralNeedleSizeServices
    {
        public void Add(EpiduralNeedleSize entity);
        public IEnumerable<EpiduralNeedleSize> GetAll();
        public EpiduralNeedleSize GetFirstOrDefault(Expression<Func<EpiduralNeedleSize, bool>> filter);
        public void Update(EpiduralNeedleSize epiduralNeedleSize);
        public void Remove(EpiduralNeedleSize entity);
        public void RemoveRange(IEnumerable<EpiduralNeedleSize> entities);
    }
}

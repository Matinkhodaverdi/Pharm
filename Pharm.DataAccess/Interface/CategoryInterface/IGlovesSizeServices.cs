using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IGlovesSizeServices
    {
        public void Add(GlovesSize entity);
        public IEnumerable<GlovesSize> GetAll();
        public GlovesSize GetFirstOrDefault(Expression<Func<GlovesSize, bool>> filter);
        public void Update(GlovesSize glovesSize);
        public void Remove(GlovesSize entity);
        public void RemoveRange(IEnumerable<GlovesSize> entities);
    }
}

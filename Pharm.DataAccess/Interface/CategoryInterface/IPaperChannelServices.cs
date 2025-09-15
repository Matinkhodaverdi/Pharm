using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IPaperChannelServices
    {
        public void Add(PaperChannel entity);
        public IEnumerable<PaperChannel> GetAll();
        public PaperChannel GetFirstOrDefault(Expression<Func<PaperChannel, bool>> filter);
        public void Update(PaperChannel paperChannel);
        public void Remove(PaperChannel entity);
        public void RemoveRange(IEnumerable<PaperChannel> entities);
    }
}

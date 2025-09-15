using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface ITrolleyServices
    {

        public void Add(TrolleyVM entity);
        IEnumerable<Trolley> GetAll();
        Trolley GetFirstOrDefault(Expression<Func<Trolley, bool>> filter);
        public void Remove(Trolley entity);
        public void RemoveRange(IEnumerable<Trolley> entities);
        public void Update(Trolley entity);
    }
}

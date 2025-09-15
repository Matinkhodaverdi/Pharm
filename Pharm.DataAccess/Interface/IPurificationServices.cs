using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IPurificationServices
    {

        public void Add(PurificationVM entity);
        IEnumerable<Purification> GetAll();
        Purification GetFirstOrDefault(Expression<Func<Purification, bool>> filter);
        public void Remove(Purification entity);
        public void RemoveRange(IEnumerable<Purification> entities);
        public void Update(Purification entity);
    }
}

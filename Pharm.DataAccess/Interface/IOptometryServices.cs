using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IOptometryServices
    {

        public void Add(OptometryVM entity);
        IEnumerable<Optometry> GetAll();
        Optometry GetFirstOrDefault(Expression<Func<Optometry, bool>> filter);
        public void Remove(Optometry entity);
        public void RemoveRange(IEnumerable<Optometry> entities);
        public void Update(Optometry entity);
    }
}

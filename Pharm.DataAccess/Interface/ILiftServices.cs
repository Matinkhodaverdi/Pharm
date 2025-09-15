using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface ILiftServices
    {

        public void Add(LiftVM entity);
        IEnumerable<Lift> GetAll();
        Lift GetFirstOrDefault(Expression<Func<Lift, bool>> filter);
        public void Remove(Lift entity);
        public void RemoveRange(IEnumerable<Lift> entities);
        public void Update(Lift entity);
    }
}

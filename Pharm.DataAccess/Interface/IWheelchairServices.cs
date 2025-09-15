using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IWheelchairServices
    {

        public void Add(WheelchairVM entity);
        IEnumerable<Wheelchair> GetAll();
        Wheelchair GetFirstOrDefault(Expression<Func<Wheelchair, bool>> filter);
        public void Remove(Wheelchair entity);
        public void RemoveRange(IEnumerable<Wheelchair> entities);
        public void Update(Wheelchair entity);
    }
}

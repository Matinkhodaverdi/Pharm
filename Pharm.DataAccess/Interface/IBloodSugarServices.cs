using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IBloodSugarServices
    {

        public void Add(BloodSugarVM entity);
        IEnumerable<BloodSugar> GetAll();
        BloodSugar GetFirstOrDefault(Expression<Func<BloodSugar, bool>> filter);
        public void Remove(BloodSugar entity);
        public void RemoveRange(IEnumerable<BloodSugar> entities);
        public void Update(BloodSugar entity);
    }
}

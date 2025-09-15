using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IPressureServices
    {

        public void Add(PressureVM entity);
        IEnumerable<Pressure> GetAll();
        Pressure GetFirstOrDefault(Expression<Func<Pressure, bool>> filter);
        public void Remove(Pressure entity);
        public void RemoveRange(IEnumerable<Pressure> entities);
        public void Update(Pressure entity);
    }
}

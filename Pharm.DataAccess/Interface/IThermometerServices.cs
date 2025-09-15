using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IThermometerServices
    {

        public void Add(ThermometerVM entity);
        IEnumerable<Thermometer> GetAll();
        Thermometer GetFirstOrDefault(Expression<Func<Thermometer, bool>> filter);
        public void Remove(Thermometer entity);
        public void RemoveRange(IEnumerable<Thermometer> entities);
        public void Update(Thermometer entity);
    }
}

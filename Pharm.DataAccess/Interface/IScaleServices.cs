using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IScaleServices
    {

        public void Add(ScaleVM entity);
        IEnumerable<Scale> GetAll();
        Scale GetFirstOrDefault(Expression<Func<Scale, bool>> filter);
        public void Remove(Scale entity);
        public void RemoveRange(IEnumerable<Scale> entities);
        public void Update(Scale entity);
    }
}

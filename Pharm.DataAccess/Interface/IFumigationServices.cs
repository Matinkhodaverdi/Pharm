using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IFumigationServices
    {

        public void Add(FumigationVM entity);
        IEnumerable<Fumigation> GetAll();
        Fumigation GetFirstOrDefault(Expression<Func<Fumigation, bool>> filter);
        public void Remove(Fumigation entity);
        public void RemoveRange(IEnumerable<Fumigation> entities);
        public void Update(Fumigation entity);
    }
}

using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IPhysiotherapyServices
    {

        public void Add(PhysiotherapyVM entity);
        IEnumerable<Physiotherapy> GetAll();
        Physiotherapy GetFirstOrDefault(Expression<Func<Physiotherapy, bool>> filter);
        public void Remove(Physiotherapy entity);
        public void RemoveRange(IEnumerable<Physiotherapy> entities);
        public void Update(Physiotherapy entity);
    }
}

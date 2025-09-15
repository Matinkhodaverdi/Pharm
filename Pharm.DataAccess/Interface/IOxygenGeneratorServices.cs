using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IOxygenGeneratorServices
    {

        public void Add(OxygenGeneratorVM entity);
        IEnumerable<OxygenGenerator> GetAll();
        OxygenGenerator GetFirstOrDefault(Expression<Func<OxygenGenerator, bool>> filter);
        public void Remove(OxygenGenerator entity);
        public void RemoveRange(IEnumerable<OxygenGenerator> entities);
        public void Update(OxygenGenerator entity);
    }
}

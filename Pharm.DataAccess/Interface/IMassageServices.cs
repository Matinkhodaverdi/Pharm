using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IMassageServices
    {

        public void Add(MassageVM entity);
        IEnumerable<Massage> GetAll();
        Massage GetFirstOrDefault(Expression<Func<Massage, bool>> filter);
        public void Remove(Massage entity);
        public void RemoveRange(IEnumerable<Massage> entities);
        public void Update(Massage entity);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IAbslangTypeServices
    {
        public void Add(AbslangType entity);
        public IEnumerable<AbslangType> GetAll();
        public AbslangType GetFirstOrDefault(Expression<Func<AbslangType, bool>> filter);
        public void Update(AbslangType abslangType);
        public void Remove(AbslangType entity);
        public void RemoveRange(IEnumerable<AbslangType> entities);
    }
}

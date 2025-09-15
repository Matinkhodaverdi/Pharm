using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IUrostomBagSizeServices
    {
        public void Add(UrostomBagSize entity);
        public IEnumerable<UrostomBagSize> GetAll();
        public UrostomBagSize GetFirstOrDefault(Expression<Func<UrostomBagSize, bool>> filter);
        public void Update(UrostomBagSize urostomBagSize);
        public void Remove(UrostomBagSize entity);
        public void RemoveRange(IEnumerable<UrostomBagSize> entities);
    }
}

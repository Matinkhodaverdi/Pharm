using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IAroundTheChestServices
    {
        public void Add(AroundTheChest entity);
        public IEnumerable<AroundTheChest> GetAll();
        public AroundTheChest GetFirstOrDefault(Expression<Func<AroundTheChest, bool>> filter);
        public void Update(AroundTheChest AroundTheChest);
        public void Remove(AroundTheChest entity);
        public void RemoveRange(IEnumerable<AroundTheChest> entities);
    }
}

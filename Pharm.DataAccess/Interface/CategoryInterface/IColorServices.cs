using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface IColorServices
    {
        public void Add(Color entity);
        public IEnumerable<Color> GetAll();
        public Color GetFirstOrDefault(Expression<Func<Color, bool>> filter);
        public void Update(Color color);
        public void Remove(Color entity);
        public void RemoveRange(IEnumerable<Color> entities);
    }
}

using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IMassageCategoryServices
    {
        public void Add(MassageCategory entity);
        public IEnumerable<MassageCategory> GetAll();
        public MassageCategory GetFirstOrDefault(Expression<Func<MassageCategory, bool>> filter);
        public void Remove(MassageCategory entity);
        public void Update(MassageCategory massageCategory);
    }
}

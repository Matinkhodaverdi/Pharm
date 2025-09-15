using Pharm.Models.Models;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{
    public interface IBrandServices
    {
        public void Add(Brand entity);
        public IEnumerable<Brand> GetAll();
        public Brand GetFirstOrDefault(Expression<Func<Brand, bool>> filter);
        public void Remove(Brand entity);
        public void Update(Brand brand);
    }
}

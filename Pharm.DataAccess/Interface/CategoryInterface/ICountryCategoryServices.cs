using Pharm.Models.Models.Category;
using System.Linq.Expressions;

namespace Pharm.DataAccess.Interface
{

    public interface ICountryCategoryServices
    {
        public void Add(CountryCategory entity);
        public IEnumerable<CountryCategory> GetAll();
        public CountryCategory GetFirstOrDefault(Expression<Func<CountryCategory, bool>> filter);
        public void Update(CountryCategory countryCategory);
        public void Remove(CountryCategory entity);
        public void RemoveRange(IEnumerable<CountryCategory> entities);
    }
}

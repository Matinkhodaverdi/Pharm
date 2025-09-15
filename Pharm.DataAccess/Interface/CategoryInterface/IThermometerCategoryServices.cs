using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface
{

    public interface IThermometerCategoryServices
    {
        public void Add(ThermometerCategory entity);
        public IEnumerable<ThermometerCategory> GetAll();
        public ThermometerCategory GetFirstOrDefault(Expression<Func<ThermometerCategory, bool>> filter);
        public void Update(ThermometerCategory thermometerCategory);
        public void Remove(ThermometerCategory entity);
        public void RemoveRange(IEnumerable<ThermometerCategory> entities);
    }
}

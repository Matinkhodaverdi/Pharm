using Pharm.Models.Models.Category;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface
{

    public interface IScaleCategoryServices
    {
        public void Add(ScaleCategory entity);
        public IEnumerable<ScaleCategory> GetAll();
        public ScaleCategory GetFirstOrDefault(Expression<Func<ScaleCategory, bool>> filter);
        public void Update(ScaleCategory scaleCategory);
        public void Remove(ScaleCategory entity);
        public void RemoveRange(IEnumerable<ScaleCategory> entities);
    }
}

using Pharm.Models.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.CategoryInterface
{
    public interface ISlimmingBeltCategoryServices
    {
        public void Add(SlimmingBeltCategory entity);
        public IEnumerable<SlimmingBeltCategory> GetAll();
        public SlimmingBeltCategory GetFirstOrDefault(Expression<Func<SlimmingBeltCategory, bool>> filter);
        public void Update(SlimmingBeltCategory slimmingBelt);
        public void Remove(SlimmingBeltCategory entity);
    }
}

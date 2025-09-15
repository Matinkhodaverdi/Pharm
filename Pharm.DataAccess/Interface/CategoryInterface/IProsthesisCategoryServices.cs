using Pharm.Models.Models.Category;
using Pharm.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface.CategoryInterface
{
    public interface IProsthesisCategoryServices
    {
        public void Add(ProsthesisCategory entity);
        public IEnumerable<ProsthesisCategory> GetAll();
        public ProsthesisCategory GetFirstOrDefault(Expression<Func<ProsthesisCategory, bool>> filter);
        public void Update(ProsthesisCategory prosthesisCategory);
        public void Remove(ProsthesisCategory entity);
       
    }
}

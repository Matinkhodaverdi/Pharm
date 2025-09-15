using Pharm.Models.Models;
using Pharm.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface
{
    public interface IWashingSetServices
    {
        public void Add(WashingSetVM entity);
        public IEnumerable<WashingSet> GetAll();
        public WashingSet GetFirstOrDefault(Expression<Func<WashingSet, bool>> filter);
        public void Remove(WashingSet entity);
        public void Update(WashingSet washingSet);
    }
}

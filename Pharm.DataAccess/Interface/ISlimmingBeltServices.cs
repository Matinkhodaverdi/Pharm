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
    public interface ISlimmingBeltServices
    {
        public void Add(SlimmingBeltVM entity);
        public IEnumerable<SlimmingBelt> GetAll();
        public SlimmingBelt GetFirstOrDefault(Expression<Func<SlimmingBelt, bool>> filter);
        public void Remove(SlimmingBelt entity);
        public void Update(SlimmingBelt entity);
    }
}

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
    public interface IMollageBreathingServices
    {
        public void Add(MollageBreathingVM entity);
        public IEnumerable<MollageBreathing> GetAll();
        public MollageBreathing GetFirstOrDefault(Expression<Func<MollageBreathing, bool>> filter);
        public void Remove(MollageBreathing entity);
        public void Update(MollageBreathing mollageBreathing);
    }
}

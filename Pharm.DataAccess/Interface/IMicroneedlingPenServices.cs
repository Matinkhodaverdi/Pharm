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
    public interface IMicroneedlingPenServices
    {
        public void Add(MicroneedlingPenVM entity);
        public IEnumerable<MicroneedlingPen> GetAll();
        public MicroneedlingPen GetFirstOrDefault(Expression<Func<MicroneedlingPen, bool>> filter);
        public void Remove(MicroneedlingPen entity);
        public void Update(MicroneedlingPen obj);
    }
}

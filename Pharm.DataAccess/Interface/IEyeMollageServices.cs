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
    public interface IEyeMollageServices
    {
        public void Add(EyeMollageVM entity);
        public IEnumerable<EyeMollage> GetAll();
        public EyeMollage GetFirstOrDefault(Expression<Func<EyeMollage, bool>> filter);
        public void Remove(EyeMollage entity);
        public void Update(EyeMollage eyeMollage);
    }
}

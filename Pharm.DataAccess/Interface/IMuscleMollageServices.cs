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
    public interface IMuscleMollageServices
    {
        public void Add(MuscleMollageVM entity);
        public IEnumerable<MuscleMollage> GetAll();
        public MuscleMollage GetFirstOrDefault(Expression<Func<MuscleMollage, bool>> filter);
        public void Remove(MuscleMollage entity);
        public void Update(MuscleMollage muscleMollage);
    }
}

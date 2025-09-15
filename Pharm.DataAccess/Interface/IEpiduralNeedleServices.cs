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
    public interface IEpiduralNeedleServices
    {
        public void Add(EpiduralNeedleVM entity);
        public IEnumerable<EpiduralNeedle> GetAll();
        public EpiduralNeedle GetFirstOrDefault(Expression<Func<EpiduralNeedle, bool>> filter);
        public void Remove(EpiduralNeedle entity);
        public void Update(EpiduralNeedle epiduralNeedle);
    }
}

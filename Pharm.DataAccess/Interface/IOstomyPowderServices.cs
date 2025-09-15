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
    public interface IOstomyPowderServices
    {
        public void Add(OstomyPowderVM entity);
        public IEnumerable<OstomyPowder> GetAll();
        public OstomyPowder GetFirstOrDefault(Expression<Func<OstomyPowder, bool>> filter);
        public void Remove(OstomyPowder entity);
        public void Update(OstomyPowder ostomyPowder);
    }
}

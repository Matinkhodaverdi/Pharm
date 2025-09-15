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
    public interface ITioletServices
    {
        public void Add(TioletVM entity);
        public IEnumerable<Tiolet> GetAll();
        public void Remove(Tiolet entity);
        public Tiolet GetFirstOrDefault(Expression<Func<Tiolet, bool>> filter);
        public void Update(Tiolet tiolet);
    }
}

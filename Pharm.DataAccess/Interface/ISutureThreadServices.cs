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
    public interface ISutureThreadServices
    {
        public void Add(SutureThreadVM entity);
        public IEnumerable<SutureThread> GetAll();
        public SutureThread GetFirstOrDefault(Expression<Func<SutureThread, bool>> filter);
        public void Remove(SutureThread entity);
        public void Update(SutureThread sutureThread);
    }
}

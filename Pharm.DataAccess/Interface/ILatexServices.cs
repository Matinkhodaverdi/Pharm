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
    public interface ILatexServices
    {
        public void Add(LatexVM entity);
        public IEnumerable<Latex> GetAll();
        public Latex GetFirstOrDefault(Expression<Func<Latex, bool>> filter);
        public void Remove(Latex entity);
        public void Update(Latex Latex);
    }
}

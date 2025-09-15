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
    public interface INitrileServices
    {
        public void Add(NitrileVM entity);
        public IEnumerable<Nitrile> GetAll();
        public Nitrile GetFirstOrDefault(Expression<Func<Nitrile, bool>> filter);
        public void Remove(Nitrile entity);
        public void Update(Nitrile Nitrile);
    }
}

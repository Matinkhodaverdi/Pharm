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
    public interface IBedServices
    {
        public void Add(BedVM entity);
        public IEnumerable<Bed> GetAll();
        public Bed GetFirstOrDefault(Expression<Func<Bed, bool>> filter);
        public void Remove(Bed entity);
        public void Update(Bed bed);
    }
}

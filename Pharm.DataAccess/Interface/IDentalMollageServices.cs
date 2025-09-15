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
    public interface IDentalMollageServices
    {
        public void Add(DentalMollageVM entity);
        public IEnumerable<DentalMollage> GetAll();
        public DentalMollage GetFirstOrDefault(Expression<Func<DentalMollage, bool>> filter);
        public void Remove(DentalMollage entity);
        public void Update(DentalMollage dentalMollage);
    }
}

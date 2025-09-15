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
    public interface IAcupunctureNeedleServices
    {
        public void Add(AcupunctureNeedleVM entity);
        public IEnumerable<AcupunctureNeedle> GetAll();
        public AcupunctureNeedle GetFirstOrDefault(Expression<Func<AcupunctureNeedle, bool>> filter);
        public void Remove(AcupunctureNeedle entity);
        public void Update(AcupunctureNeedle acupunctureNeedle);
    }
}

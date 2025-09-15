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
    public interface IECGPaperServices
    {
        public void Add(ECGPaperVM entity);
        public IEnumerable<ECGPaper> GetAll();
        public ECGPaper GetFirstOrDefault(Expression<Func<ECGPaper, bool>> filter);
        public void Remove(ECGPaper entity);
        public void Update(ECGPaper ECGPaper);
    }
}

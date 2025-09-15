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
    public interface IOstomyPasteServices
    {
        public void Add(OstomyPasteVM entity);
        public IEnumerable<OstomyPaste> GetAll();
        public OstomyPaste GetFirstOrDefault(Expression<Func<OstomyPaste, bool>> filter);
        public void Remove(OstomyPaste entity);
        public void Update(OstomyPaste ostomyPaste);
    }
}

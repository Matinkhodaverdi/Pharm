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
    public interface ISurfaceServices
    {
        public void Add(SurfaceVM entity);
        public IEnumerable<Surface> GetAll();
        public Surface GetFirstOrDefault(Expression<Func<Surface, bool>> filter);
        public void Remove(Surface entity);
        public void Update(Surface surface);
    }
}

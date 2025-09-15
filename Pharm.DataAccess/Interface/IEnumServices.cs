using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Interface
{
    public interface IEnumServices
    {
        public IEnumerable<SelectListItem> GetEnumList<TEnum>() where TEnum : Enum;
    }
}

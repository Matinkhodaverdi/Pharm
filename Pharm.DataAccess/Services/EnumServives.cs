using Microsoft.AspNetCore.Mvc.Rendering;
using Pharm.DataAccess.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.DataAccess.Services
{
    public class EnumServives : IEnumServices
    {
        public IEnumerable<SelectListItem> GetEnumList<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum)).Cast<TEnum>()
                 .Select(x => new SelectListItem
                 {
                     Value = ((int)(object)x).ToString(),
                     Text = GetEnumDisplayName(x)
                 });
        }

        private static string GetEnumDisplayName(Enum Value)
        {
            var Filed = Value.GetType().GetField(Value.ToString());
            var attribute = Filed?.GetCustomAttribute<DisplayAttribute>();
            return attribute?.Name ?? Value.ToString();
        }
    }
}

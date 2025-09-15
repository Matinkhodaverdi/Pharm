using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Enum
{
    public enum TimerEnum
    {
        [Display(Name ="دارد")]
        Yes = 0,

        [Display(Name = "ندارد")]
        No = 1,
    }
}

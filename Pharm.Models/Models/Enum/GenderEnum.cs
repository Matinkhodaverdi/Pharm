using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Pharm.Models.Models.Enum
{
    public enum GenderEnum
    {
        [Display(Name="پلاستیکی")]
        Plastic = 0,

        [Display(Name = "شیشه ای")]
        Glass = 1,

        [Display(Name = "فلزی")]
        Metallic = 3,

        [Display(Name = "آلومینیومی")]
        Aluminum = 4,
    }
}

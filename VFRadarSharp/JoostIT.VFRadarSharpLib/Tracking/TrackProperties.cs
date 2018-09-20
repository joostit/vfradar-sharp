using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    [Flags]
    public enum TrackProperties
    {
        None = 0x0000,
        TrackId = 0x0001,
        Registration = 0x0002,
        State = 0x0004,

        All = 0x0007,
    }
}

using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    public interface IDataParser
    {
        List<AircraftTrack> Read(bool raiseNewUpdateEvent = true);
    }
}

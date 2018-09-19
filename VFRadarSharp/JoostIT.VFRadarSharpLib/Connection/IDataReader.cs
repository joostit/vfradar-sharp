using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public interface IDataParser
    {
        void StartReading();
        List<AircraftTrack> DoSingleRead(bool raiseNewUpdateEvent = true);
    }
}

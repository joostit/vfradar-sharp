using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.Tracking.VFRadarSharpLib
{
    public class AircraftTrack
    {
        public int TrackID { get; set; }

        public String Registration { get; set; }

        public AirborneStates State { get; set; }

    }
}

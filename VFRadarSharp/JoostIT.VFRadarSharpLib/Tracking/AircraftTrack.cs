using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    public class AircraftTrack
    {
        public int TrackId { get; set; }

        public String Registration { get; set; }

        public Boolean HasRegistration
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Registration);
            }
        }

        public AirborneStates State { get; set; } = AirborneStates.Unknown;

    }
}

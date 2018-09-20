using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{

    public delegate void TrackEventHandler(object sender, TrackEventArgs args);

    public class TrackEventArgs : EventArgs
    {
        public TrackProperties Properties { get; private set; }
        public AircraftTrack Track { get; private set; }

        public TrackEventArgs(AircraftTrack track, TrackProperties properties)
        {
            this.Track = track;
            this.Properties = properties;
        }

    }
}

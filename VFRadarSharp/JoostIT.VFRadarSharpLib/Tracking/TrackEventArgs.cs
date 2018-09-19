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

        public AircraftTrack Track { get; private set; }

        public TrackEventArgs(AircraftTrack track)
        {
            this.Track = track;
        }

    }
}

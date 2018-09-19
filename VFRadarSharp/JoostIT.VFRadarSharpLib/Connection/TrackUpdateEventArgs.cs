using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Connection
{

    public delegate void TrackUpdateEventHandler(object sender, TrackUpdateEventArgs args);

    public class TrackUpdateEventArgs : EventArgs
    {

        public List<AircraftTrack> Tracks { get; private set; }

        public TrackUpdateEventArgs(List<AircraftTrack> tracks)
        {
            this.Tracks = tracks;
        }

    }
}

using JoostIT.VFRadarSharpLib.Tracking;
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
        public Boolean IsSuccesfull
        {
            get;
            private set;
        }

        public List<AircraftTrack> Tracks { get; private set; }

        public TrackUpdateEventArgs()
        {
            IsSuccesfull = false;
            this.Tracks = new List<AircraftTrack>();
        }

        public TrackUpdateEventArgs(List<AircraftTrack> tracks)
        {
            IsSuccesfull = (tracks != null);
            this.Tracks = tracks;
        }

        public TrackUpdateEventArgs(bool isSuccessful, List<AircraftTrack> tracks)
        {
            IsSuccesfull = isSuccessful;
            this.Tracks = new List<AircraftTrack>();
        }
    }
}

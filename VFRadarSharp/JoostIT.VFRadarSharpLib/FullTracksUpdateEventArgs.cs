using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{

    public delegate void FullTracksUpdateEventHandler(object sender, FullTracksUpdateEventArgs args);


    public class FullTracksUpdateEventArgs : EventArgs
    {

        /// <summary>
        /// Gets the full list of currently tracked aircraft
        /// </summary>
        public List<AircraftTrack> AllTracks { get; private set; }

        public FullTracksUpdateEventArgs(List<AircraftTrack> allTracks)
        {
            this.AllTracks = allTracks;
        }


    }
}

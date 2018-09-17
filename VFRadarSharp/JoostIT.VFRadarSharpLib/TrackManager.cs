using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class TrackManager : ITrackList
    {

        private readonly IVFRadarCoreDataProvider connection;

        private readonly List<AircraftTrack> tracks = new List<AircraftTrack>();


        public TrackManager(IVFRadarCoreDataProvider connection)
        {
            this.connection = connection;
        }


        internal void ProcessFullUpdate(List<AircraftTrack> allTracks)
        {

        }

    }
}

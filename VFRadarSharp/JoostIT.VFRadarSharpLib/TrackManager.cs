using JoostIT.Tracking.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class TrackManager : ITrackList
    {
        private readonly List<AircraftTrack> tracks = new List<AircraftTrack>();

        public TrackManager(ITrackUpdateProvider updateProvider)
        {
            updateProvider.NewUpdate += UpdateProvider_NewUpdate;
        }

        private void UpdateProvider_NewUpdate(object sender, TrackUpdateEventArgs args)
        {
            
        }
    }
}

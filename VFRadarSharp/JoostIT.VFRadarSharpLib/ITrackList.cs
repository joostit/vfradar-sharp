using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public interface ITrackList
    {
        event TrackEventHandler TrackAdded;
        event TrackEventHandler TrackRemoved;
        event TrackEventHandler TrackUpdated;
        event UpdateStateEventHandler UpdateSuccessChanged;

        Boolean UpdateSuccess { get; }

        int Count { get; }
        int RegistrationsCount { get; }
        AircraftTrack this[string registration] { get; }
        AircraftTrack this[int trackId] { get; }

        /// <summary>
        /// returns a copy of the internal list with tracks
        /// </summary>
        /// <returns></returns>
        List<AircraftTrack> GetCollectionCopy();
    }
}

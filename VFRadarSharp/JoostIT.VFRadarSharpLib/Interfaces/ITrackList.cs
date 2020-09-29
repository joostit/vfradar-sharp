using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    /// <summary>
    /// Interface for accessing Tracks
    /// </summary>
    public interface ITrackList
    {
        /// <summary>
        /// Gets raised when a track has been added
        /// </summary>
        event TrackEventHandler TrackAdded;

        /// <summary>
        /// Gets raised when a track has been removed
        /// </summary>
        event TrackEventHandler TrackRemoved;

        /// <summary>
        /// Gets raised when a track has updated data
        /// </summary>
        event TrackEventHandler TrackUpdated;

        /// <summary>
        /// Gets raised when the connection state changed
        /// </summary>
        event UpdateStateEventHandler ConnectionStateChanged;

        /// <summary>
        /// Gets whether the last update was successfull
        /// </summary>
        Boolean UpdateSuccess { get; }

        /// <summary>
        /// Gets the total number of tracks
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Gets the number of tracks with a valid aircraft registration
        /// </summary>
        int RegistrationsCount { get; }

        /// <summary>
        /// Gets a specific track by its registration
        /// </summary>
        /// <param name="registration"></param>
        /// <returns></returns>
        AircraftTrack this[string registration] { get; }

        /// <summary>
        /// Gets a specific track by its registration
        /// </summary>
        /// <param name="registration"></param>
        /// <returns></returns>
        AircraftTrack this[AircraftRegistration registration] { get; }

        /// <summary>
        /// Gets a track by its TrackID
        /// </summary>
        /// <param name="trackId"></param>
        /// <returns></returns>
        AircraftTrack this[int trackId] { get; }

        /// <summary>
        /// returns a copy of the internal list with tracks
        /// </summary>
        /// <returns></returns>
        List<AircraftTrack> GetCollectionCopy();
    }
}

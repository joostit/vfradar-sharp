using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    /// <summary>
    /// Defines the event handler for handling Track updates
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void TrackUpdateEventHandler(object sender, TrackUpdateEventArgs e);


    /// <summary>
    /// Event args for Track updates
    /// </summary>
    public class TrackUpdateEventArgs : EventArgs
    {
        /// <summary>
        /// Gets whether the update was successfull. If false, the Tracks properties is not guarenteed to have a valid value
        /// </summary>
        public Boolean IsSuccesfull
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the list of Tracks in this update
        /// </summary>
        public List<AircraftTrack> Tracks { get; private set; }
        
        /// <summary>
        /// Constructor. IsSuccessful is set according to (tracks != null)
        /// </summary>
        /// <param name="tracks"></param>
        public TrackUpdateEventArgs(List<AircraftTrack> tracks)
        {
            IsSuccesfull = (tracks != null);
            this.Tracks = tracks;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="isSuccessful"></param>
        /// <param name="tracks"></param>
        public TrackUpdateEventArgs(bool isSuccessful, List<AircraftTrack> tracks)
        {
            IsSuccesfull = isSuccessful;
            this.Tracks = tracks;
        }
    }
}

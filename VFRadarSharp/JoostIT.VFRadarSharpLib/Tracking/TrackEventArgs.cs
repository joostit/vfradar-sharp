using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Defines the event handler for Trak events
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void TrackEventHandler(object sender, TrackEventArgs e);

    /// <summary>
    /// Track event arguments
    /// </summary>
    public class TrackEventArgs : EventArgs
    {

        /// <summary>
        /// Gets the aircraftTrack as it was in its previous state. Can be null
        /// </summary>
        public AircraftTrack TrackBeforeUpdate { get; private set; }

        /// <summary>
        /// Gets which track properties involved
        /// </summary>
        public TrackProperties Properties { get; private set; }

        /// <summary>
        /// Gets the track object
        /// </summary>
        public AircraftTrack Track { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="track"></param>
        /// <param name="properties"></param>
        public TrackEventArgs(AircraftTrack track, TrackProperties properties) :
            this(track, null, properties)
        { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="track"></param>
        /// <param name="oldTrack"></param>
        /// <param name="properties"></param>
        public TrackEventArgs(AircraftTrack track, AircraftTrack oldTrack, TrackProperties properties)
        {
            this.Track = track;
            this.Properties = properties;
            this.TrackBeforeUpdate = oldTrack;
        }

    }
}

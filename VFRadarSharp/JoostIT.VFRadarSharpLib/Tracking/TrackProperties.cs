using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Flags which define the available AircraftTrack properties
    /// </summary>
    [Flags]
    public enum TrackProperties
    {
        /// <summary>
        /// No properties
        /// </summary>
        None = 0x0000,

        /// <summary>
        /// The TrackID
        /// </summary>
        TrackId = 0x0001,

        /// <summary>
        /// The registration
        /// </summary>
        Registration = 0x0002,

        /// <summary>
        /// The state
        /// </summary>
        State = 0x0004,

        /// <summary>
        /// All properties
        /// </summary>
        All = 0x0007,
    }
}

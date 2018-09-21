using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    /// <summary>
    /// Intereface for track update data providers
    /// </summary>
    public interface ITrackUpdateProvider
    {
        /// <summary>
        /// Gets raised when there's a new track update available
        /// </summary>
        event TrackUpdateEventHandler NewUpdate;
    }
}

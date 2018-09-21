using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    /// <summary>
    /// Defines the consumer API to VFRadarCore
    /// </summary>
    public interface IVFRadarCore
    {
        /// <summary>
        /// Gets the access interface to the tracked aircraft
        /// </summary>
        ITrackList Tracks { get; }
    }
}

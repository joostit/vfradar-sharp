using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    /// <summary>
    /// Interface for data sources providing a string object
    /// </summary>
    public interface IStringDataProvider
    {
        /// <summary>
        /// Gets raised when there's new data available
        /// </summary>
        event StringDataUpdateEventHandler NewData;
    }
}

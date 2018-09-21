using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Event handler for handling update state events
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void UpdateStateEventHandler(object sender, UpdateStateEventArgs e);

    /// <summary>
    /// Update state event arguments
    /// </summary>
    public class UpdateStateEventArgs : EventArgs
    {
        /// <summary>
        /// Gets whether the new update state is successful
        /// </summary>
        public bool IsSuccess { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="isSuccess"></param>
        public UpdateStateEventArgs(bool isSuccess)
        {
            IsSuccess = isSuccess;
        }
    }
}

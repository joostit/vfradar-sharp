using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    /// <summary>
    /// The error event handler
    /// </summary>
    /// <param name="sender">Event sender</param>
    /// <param name="e">Event args</param>
    public delegate void ErrorEventHandler(object sender, ErrorEventArgs e);

    /// <summary>
    /// Holds error event information
    /// </summary>
    public class ErrorEventArgs : EventArgs
    {

        /// <summary>
        /// Gets the exception information
        /// </summary>
        public Exception Exception { get; private set; }

        /// <summary>
        /// Gets if this object carries exception information
        /// </summary>
        public Boolean HasException
        {
            get
            {
                return this.Exception != null;
            }
        }

        /// <summary>
        /// Gets the error message
        /// </summary>
        public String ErrorMessage { get; private set; }
        
        /// <summary>
        /// Constructor. Sets the message according to the exception message
        /// </summary>
        /// <param name="exception">The exception</param>
        public ErrorEventArgs(Exception exception)
        {
            this.Exception = exception;
            this.ErrorMessage = exception.Message;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Error message to set</param>
        /// <param name="exception">An Exception object</param>
        public ErrorEventArgs(String message, Exception exception)
        {
            this.ErrorMessage = message;
            this.Exception = exception;
        }

    }
}

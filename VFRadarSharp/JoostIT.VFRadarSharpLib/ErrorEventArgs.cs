using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public delegate void ErrorEventHandler(object sender, ErrorEventArgs args);

    public class ErrorEventArgs : EventArgs
    {

        public Exception Exception { get; private set; }

        public Boolean HasException
        {
            get
            {
                return this.Exception != null;
            }
        }


        public String ErrorMessage { get; private set; }

        public ErrorEventArgs(String message)
        {
            this.ErrorMessage = message;
        }

        public ErrorEventArgs(Exception exception)
        {
            this.Exception = exception;
            this.ErrorMessage = exception.Message;
        }

        public ErrorEventArgs(String message, Exception exception)
        {
            this.ErrorMessage = message;
            this.Exception = exception;
        }

    }
}

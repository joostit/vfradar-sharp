using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.CoreSimulator
{
    public delegate void ServerStatusEventHandler(object o, ServerStatusEventArgs args);

    public class ServerStatusEventArgs : EventArgs
    {

        public bool IsSuccess { get; private set; }
        public String ErrorMessage { get; private set; }

        public ServerStatusEventArgs(bool success, string message)
        {
            this.IsSuccess = success;
            this.ErrorMessage = message;
        }

    }
}

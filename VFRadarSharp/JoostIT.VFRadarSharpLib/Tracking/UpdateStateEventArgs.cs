using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{

    public delegate void UpdateStateEventHandler(object sender, UpdateStateEventArgs args);

    public class UpdateStateEventArgs : EventArgs
    {
        public bool IsSuccess { get; private set; }

        public UpdateStateEventArgs(bool isSuccess)
        {
            IsSuccess = isSuccess;
        }
    }
}

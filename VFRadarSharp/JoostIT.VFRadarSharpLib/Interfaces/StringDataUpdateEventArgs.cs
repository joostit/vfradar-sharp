using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{

    public delegate void StringDataUpdateEventHandler(object sender, StringDataUpdateEventArgs args);

    public class StringDataUpdateEventArgs : EventArgs
    {
        public String Data { get; private set; }

        public bool IsSuccessful { get; private set; }

        public StringDataUpdateEventArgs()
            : this(null, false)
        {
        }

        public StringDataUpdateEventArgs(String data)
            : this(data, (data != null))
        {
        }
        
        public StringDataUpdateEventArgs(String data, bool isSuccessful)
        {
            Data = data;
            IsSuccessful = isSuccessful;
        }
    }
}

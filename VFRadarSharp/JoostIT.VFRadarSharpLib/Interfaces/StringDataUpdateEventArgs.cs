using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    /// <summary>
    /// Event handler for taking stirng updates
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void StringDataUpdateEventHandler(object sender, StringDataUpdateEventArgs e);

    /// <summary>
    /// String data update event args
    /// </summary>
    public class StringDataUpdateEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the String data
        /// </summary>
        public String Data { get; private set; }

        /// <summary>
        /// Returns this DataUpdate was created successfully. If not, the Data property might be invalid
        /// </summary>
        public bool IsSuccessful { get; private set; }

        /// <summary>
        /// COnstructor. If data equals null, the IsSuccessful proeprty is set to false. Otherwise to true.
        /// </summary>
        /// <param name="data">The data</param>
        public StringDataUpdateEventArgs(String data)
            : this(data, (data != null))
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="data"></param>
        /// <param name="isSuccessful"></param>
        public StringDataUpdateEventArgs(String data, bool isSuccessful)
        {
            Data = data;
            IsSuccessful = isSuccessful;
        }
    }
}

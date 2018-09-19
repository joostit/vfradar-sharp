using JoostIT.VFRadarSharpLib.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests
{
    public class PollConnectorMock : IPollConnector
    {

        public string StringToRead { get; set; }

        public int ReadCount { get; private set; } = 0;

        public string Read()
        {
            ReadCount++;
            return StringToRead;
        }
    }
}

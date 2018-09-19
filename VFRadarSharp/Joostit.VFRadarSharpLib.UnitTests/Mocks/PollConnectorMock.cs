using Joostit.VFRadarSharpLib.UnitTests.JsonParsing;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Mocks
{
    public class PollConnectorMock : IStringDataProvider
    {

        public string NextStringToRead { get; set; }

        public int ReadCount { get; private set; } = 0;

        public string Read()
        {
            ReadCount++;
            return NextStringToRead;
        }

        public void LoadStimulus(JsonStimulus stimulus)
        {
            NextStringToRead = TestStringLoader.Load(stimulus);
        }
    }
}

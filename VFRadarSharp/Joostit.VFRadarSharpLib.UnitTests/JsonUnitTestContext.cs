using JoostIT.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests
{
    public class JsonUnitTestContext
    {
        public PollReaderMock ReaderMock { get; private set; }
        public JsonDataReader JSonParser { get; private set; }

        public JsonUnitTestContext()
        {
            ReaderMock = new PollReaderMock();
            JSonParser = new JsonDataReader(ReaderMock);
        }
    }
}

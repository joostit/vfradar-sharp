using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib.JsonParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.JsonParsing
{
    public class JsonUnitTestContext
    {
        public PollConnectorMock ReaderMock { get; private set; }
        public JsonParser JSonParser { get; private set; }

        public JsonUnitTestContext()
        {
            ReaderMock = new PollConnectorMock();
            JSonParser = new JsonParser(ReaderMock);
        }
    }
}

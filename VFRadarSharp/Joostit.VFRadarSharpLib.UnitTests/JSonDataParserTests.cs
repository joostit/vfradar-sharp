using Joostit.VFRadarSharpLib.UnitTests.Data;
using JoostIT.Tracking.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests
{
    [TestClass]
    public class JSonDataParserTests
    {
        private const string emptyJsonArray = @"Data\EmptyJsonArray.json";




        [TestMethod]
        [DeploymentItem(emptyJsonArray, "Data")]
        public void TestEmptyJsonArrayResultsInZeroTracks()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();

            context.ReaderMock.StringToRead = TestStringLoader.Load(emptyJsonArray);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();
        
            Assert.AreEqual(1, context.ReaderMock.ReadCount, "Expected exactly one read operation to the pollConnector");
            Assert.AreEqual(0, tracks.Count, "There should be no track objects read from the empty JSON array");

        }



        private JsonUnitTestContext InitializeMockedJsonConnection()
        {
            return new JsonUnitTestContext();
        }


    }
}

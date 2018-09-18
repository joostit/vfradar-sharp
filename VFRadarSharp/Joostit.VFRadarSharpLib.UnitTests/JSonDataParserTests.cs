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
        [TestMethod]
        [DeploymentItem(JsonTestData.EmptyJsonArrayFile, "Data")]
        public void TestEmptyJsonArrayResultsInZeroTracks()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.EmptyJsonArrayFile);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            Assert.AreEqual<int>(1, context.ReaderMock.ReadCount, "Expected exactly one read operation to the pollConnector");
            Assert.AreEqual<int>(0, tracks.Count, "There should be no track objects read from the empty JSON array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackAirborneStateFile, "Data")]
        public void TestSingleTrackCreatesSingleTrackInList()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackAirborneState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            Assert.AreEqual<int>(1, context.ReaderMock.ReadCount, "Expected exactly one read operation to the pollConnector");
            ValidateSingleTrackInList(tracks);
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackUnknownJSonKeyFile, "Data")]
        public void TestSingleTrackWithUnknownJsonKeyCreatesSingleValidTrackInList()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackUnknownJSonKey);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreNotEqual<String>(JsonTestData.SingleTrackUnknownJSonKey.ExpectedResult.Registration, tracks[0].Registration, "Invalid registration when there's an invalid key in the Json object");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackAirborneStateFile, "Data")]
        public void TestSingleTrackRegistration()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackAirborneState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);

            Assert.AreEqual<bool>(JsonTestData.SingleTrackAirborneState.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should have a registration");
            Assert.AreEqual<String>(JsonTestData.SingleTrackAirborneState.ExpectedResult.Registration, tracks[0].Registration, "The AircraftTrack registration does not match that in the JSON Array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackNoRegFile, "Data")]
        public void TestSingleTrackNoRegistration()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackNoReg);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);

            Assert.AreEqual<bool>(JsonTestData.SingleTrackNoReg.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should not have a registration");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackAirborneStateFile, "Data")]
        public void TestSingleTrackTrackId()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackAirborneState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreEqual<int>(JsonTestData.SingleTrackAirborneState.ExpectedResult.TrackId, tracks[0].TrackId, "The AircraftTrack TrackID does not match that in the JSON Array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackAirborneStateFile, "Data")]
        public void TestSingleTrackAirborneState()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackAirborneState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(JsonTestData.SingleTrackAirborneState.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackGroundStateFile, "Data")]
        public void TestSingleTrackGroundState()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackGroundState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(JsonTestData.SingleTrackGroundState.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackUnknownStateFile, "Data")]
        public void TestSingleTrackUnknownState()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackUnknownState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(JsonTestData.SingleTrackUnknownState.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackNoStateFile, "Data")]
        public void TestSingleTrackNoState()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackNoState);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            ValidateSingleTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(JsonTestData.SingleTrackNoState.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }
        
        [TestMethod]
        [DeploymentItem(JsonTestData.InvalidJsonMarkupFile, "Data")]
        public void TestInvalidJsonMarkupResultsInEmptyListWithoutException()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.InvalidJsonMarkup);

            try
            {
                List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();
                Assert.AreEqual<int>(JsonTestData.SingleTrackNoState.ExpectedResults.Count, tracks.Count, "Expected zero AircraftTrack objects after reading invalid JSON markup");
            }
            catch (Exception ex)
            {
                Assert.Fail("Didn't expect an Exception when trying to read invalid JSON Markup. Instead got: " + ex.ToString());
            }

        }

        [TestMethod]
        [DeploymentItem(JsonTestData.NoJsonArrayFile, "Data")]
        public void TestNoJsonArrayFileResultsInEmptyList()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.NoJsonArray);

            try
            {
                List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();
                Assert.AreEqual<int>(JsonTestData.SingleTrackNoState.ExpectedResults.Count, tracks.Count, "Expected zero AircraftTrack objects after reading invalid JSON markup");
            }
            catch (Exception ex)
            {
                Assert.Fail("Didn't expect an Exception when reading data which isn't a JSON array, but an object instead. Instead got: " + ex.ToString());
            }

        }

        [TestMethod]
        [DeploymentItem(JsonTestData.SingleTrackNoTrackIdFile, "Data")]
        public void TestSingleTrackNoTrackId()
        {
            JsonUnitTestContext context = InitializeMockedJsonConnection();
            context.ReaderMock.StringToRead = TestStringLoader.Load(JsonTestData.SingleTrackNoTrackId);

            List<AircraftTrack> tracks = context.JSonParser.DoSingleRead();

            Assert.AreEqual<int>(JsonTestData.SingleTrackNoTrackId.ExpectedResults.Count, tracks.Count, "There should not be a AircraftTrack object in the results, because it doesn't have a TrackID");
        }


        private void ValidateSingleTrackInList(List<AircraftTrack> tracks)
        {
            Assert.AreEqual<int>(1, tracks.Count, "There should be exactly one resulting AircraftTrack object returned after reading from the JSON array");
        }


        private JsonUnitTestContext InitializeMockedJsonConnection()
        {
            return new JsonUnitTestContext();
        }


    }
}

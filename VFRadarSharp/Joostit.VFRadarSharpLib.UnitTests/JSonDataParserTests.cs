using Joostit.VFRadarSharpLib.UnitTests.Data;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.Tracking.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib.Connection;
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
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, "Data")]
        public void ValidateThatNewUpdateEventIsRaisedAfterRead()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateAsserter = new EventAssert<TrackUpdateEventArgs>((s, e) =>
            {
                Assert.AreEqual<bool>(true, e.IsSuccesfull, "The NewUpdate event should indicate a succesfull update");
                Assert.AreEqual<int>(stimulus.ExpectedResults.Count, e.Tracks.Count, "Expected to have one track in the NewUpdate event");
            });
            context.JSonParser.NewUpdate += newUpdateAsserter.HandleEvent;

            List<AircraftTrack> tracks = context.JSonParser.Read();

            newUpdateAsserter.AssertRaiseCount(1, "Expected the NewUpdate event to be raised exactly one time");
        }

        [TestMethod]
        [DeploymentItem(JsonStimuli.InvalidJsonMarkupFile, "Data")]
        public void ValidateThatNewUpdateEventIsRaisedAfterFailedRead()
        {
            TestStimulus stimulus = JsonStimuli.InvalidJsonMarkup;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateAsserter = new EventAssert<TrackUpdateEventArgs>((s, e) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "The NewUpdate event should indicate a failed update");
                Assert.IsNull(e.Tracks, "The Tracks list is expected to be null after a failed read operation");
            });
            context.JSonParser.NewUpdate += newUpdateAsserter.HandleEvent;

            List<AircraftTrack> tracks = context.JSonParser.Read();

            newUpdateAsserter.AssertRaiseCount(1, "Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.EmptyJsonArrayFile, "Data")]
        public void EmptyJsonArrayResultsInZeroTracks()
        {
            TestStimulus stimulus = JsonStimuli.EmptyJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(stimulus.ExpectedResults.Count, tracks.Count, "There should be no track objects read from the empty JSON array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, "Data")]
        public void SingleTrackCreatesSingleTrackInList()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(1, context.ReaderMock.ReadCount, "Expected exactly one read operation to the pollConnector");
            ValidateExactlyOneTrackInList(tracks);
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownJSonKeyFile, "Data")]
        public void SingleTrackWithUnknownJsonKeyCreatesSingleValidTrackInList()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackUnknownJSonKey;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<String>(stimulus.ExpectedResult.Registration, tracks[0].Registration, "Invalid registration when there's an invalid key in the Json object");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, "Data")]
        public void SingleTrackRegistration()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);

            Assert.AreEqual<bool>(stimulus.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should have a registration");
            Assert.AreEqual<String>(stimulus.ExpectedResult.Registration, tracks[0].Registration, "The AircraftTrack registration does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoRegFile, "Data")]
        public void SingleTrackNoRegistration()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackNoReg;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);

            Assert.AreEqual<bool>(stimulus.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should not have a registration");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, "Data")]
        public void SingleTrackTrackId()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<int>(stimulus.ExpectedResult.TrackId, tracks[0].TrackId, "The AircraftTrack TrackID does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, "Data")]
        public void SingleTrackAirborneState()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackGroundStateFile, "Data")]
        public void SingleTrackGroundState()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackGroundState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownStateFile, "Data")]
        public void SingleTrackUnknownState()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackUnknownState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoStateFile, "Data")]
        public void SingleTrackNoState()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackNoState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.MultipleTracksFile, "Data")]
        public void ThreeJsonObjectsCreateThreeTracks()
        {
            TestStimulus stimulus = JsonStimuli.MultipleTracks;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(stimulus.ExpectedResults.Count, tracks.Count, "Invalid number of returned tracks");

            for(int index = 0; index < tracks.Count; index++)
            {
                AssertCompleteTrackObject(stimulus.ExpectedResults[index], tracks[index], "Asserting track object with index " + index.ToString() + ": ");
            }
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.InvalidJsonMarkupFile, "Data")]
        public void InvalidJsonMarkupResultsInNullListWithoutException()
        {
            TestStimulus stimulus = JsonStimuli.InvalidJsonMarkup;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            AssertUtils.AssertNoThrow(() =>
            {
                List<AircraftTrack> tracks = context.JSonParser.Read();
                Assert.IsNull(tracks, "Expected the Read method to return null after reading invalid JSON markup");
            }, "Didn't expect an Exception when trying to read invalid JSON Markup.");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.NoJsonArrayFile, "Data")]
        public void NoJsonArrayFileResultsInEmptyList()
        {
            TestStimulus stimulus = JsonStimuli.NoJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            AssertUtils.AssertNoThrow(() =>
            {
                List<AircraftTrack> tracks = context.JSonParser.Read();
                Assert.IsNull(tracks, "Expected the Read method to return null after reading invalid JSON markup");
            }, "Didn't expect an Exception when reading data which isn't a JSON array, but an object instead.");

        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoTrackIdFile, "Data")]
        public void SingleTrackNoTrackId()
        {
            TestStimulus stimulus = JsonStimuli.SingleTrackNoTrackId;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(stimulus.ExpectedResults.Count, tracks.Count, "There should not be a AircraftTrack object in the results, because it doesn't have a TrackID");
        }


        private void AssertCompleteTrackObject(AircraftTrack expected, AircraftTrack actual, String messagePrefix)
        {
            Assert.AreEqual<bool>(expected.HasRegistration, actual.HasRegistration, messagePrefix + " \n" + "Mismatch in the HasRegistration property");
            if (expected.HasRegistration)
            {
                Assert.AreEqual<String>(expected.Registration, actual.Registration, messagePrefix + " \n" + "Mismatch in the Registration property");
            }
            Assert.AreEqual<AirborneStates>(expected.State, actual.State, messagePrefix + " \n" + "Mismatch in the State property");
        }


        private void ValidateExactlyOneTrackInList(List<AircraftTrack> tracks)
        {
            Assert.AreEqual<int>(1, tracks.Count, "There should be exactly one resulting AircraftTrack object returned after reading from the JSON array");
        }


        private JsonUnitTestContext ArrangeMockedJsonConnection(TestStimulus stimulus)
        {
            JsonUnitTestContext context = new JsonUnitTestContext();
            context.ReaderMock.StringToRead = TestStringLoader.Load(stimulus);
            return context;
        }

    }
}

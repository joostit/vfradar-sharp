using Joostit.VFRadarSharpLib.UnitTests.JsonParsing;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib.Connection;
using JoostIT.VFRadarSharpLib.Tracking;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Tests
{
    [TestClass]
    public class JSonParserTests
    {

        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void ValidateThatNewUpdateEventIsRaisedAfterRead()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(true, e.IsSuccesfull, "The NewUpdate event should indicate a succesfull update");
                Assert.AreEqual<int>(stimulus.ExpectedResults.Count, e.Tracks.Count, "Expected to have one track in the NewUpdate event");
            });

            List<AircraftTrack> tracks = context.JSonParser.Read();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.InvalidJsonMarkupFile, JsonStimuli.DataFolder)]
        public void ValidateThatUnsuccessfulUpdateEventIsRaisedAfterFailedRead()
        {
            JsonStimulus stimulus = JsonStimuli.InvalidJsonMarkup;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateAsserter = new EventAssert<TrackUpdateEventArgs>();
            newUpdateAsserter.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "The NewUpdate event should indicate a failed update");
                Assert.IsNull(e.Tracks, "The Tracks list is expected to be null after a failed read operation");
            });

            List<AircraftTrack> tracks = context.JSonParser.Read();

            newUpdateAsserter.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.EmptyJsonArrayFile, JsonStimuli.DataFolder)]
        public void EmptyJsonArrayResultsInZeroTracks()
        {
            JsonStimulus stimulus = JsonStimuli.EmptyJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(stimulus.ExpectedResults.Count, tracks.Count, "There should be no track objects read from the empty JSON array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackCreatesSingleTrackInList()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(1, context.ReaderMock.ReadCount, "Expected exactly one read operation to the pollConnector");
            ValidateExactlyOneTrackInList(tracks);
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownJSonKeyFile, JsonStimuli.DataFolder)]
        public void SingleTrackWithUnknownJsonKeyCreatesSingleValidTrackInList()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackUnknownJSonKey;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<String>(stimulus.ExpectedResult.Registration, tracks[0].Registration, "Invalid registration when there's an invalid key in the Json object");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackRegistration()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);

            Assert.AreEqual<bool>(stimulus.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should have a registration");
            Assert.AreEqual<String>(stimulus.ExpectedResult.Registration, tracks[0].Registration, "The AircraftTrack registration does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoRegFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoRegistration()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoReg;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);

            Assert.AreEqual<bool>(stimulus.ExpectedResult.HasRegistration, tracks[0].HasRegistration, "The AircraftTrack read from JSON should not have a registration");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackTrackId()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<int>(stimulus.ExpectedResult.TrackId, tracks[0].TrackId, "The AircraftTrack TrackID does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackAirborneState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackGroundStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackGroundState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackGroundState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackUnknownState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackUnknownState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackInvalidStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackInvalidState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackInvalidState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object should be unknown if there's an invalid value in the Json");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            ValidateExactlyOneTrackInList(tracks);
            Assert.AreEqual<AirborneStates>(stimulus.ExpectedResult.State, tracks[0].State, "The AircraftTrack State in the AircraftTrack object should be Unknown when no State is mentioned in Json");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.MultipleTracksFile, JsonStimuli.DataFolder)]
        public void ThreeJsonObjectsCreateThreeTracks()
        {
            JsonStimulus stimulus = JsonStimuli.MultipleTracks;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            List<AircraftTrack> tracks = context.JSonParser.Read();

            Assert.AreEqual<int>(stimulus.ExpectedResults.Count, tracks.Count, "Invalid number of returned tracks");

            for(int index = 0; index < tracks.Count; index++)
            {
                AssertCompleteTrackObject(stimulus.ExpectedResults[index], tracks[index], "Asserting track object with index " + index.ToString() + ": ");
            }
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.InvalidJsonMarkupFile, JsonStimuli.DataFolder)]
        public void InvalidJsonMarkupResultsInNullListWithoutException()
        {
            JsonStimulus stimulus = JsonStimuli.InvalidJsonMarkup;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            AssertUtils.AssertNoThrow("Didn't expect an Exception when trying to read invalid JSON Markup.", () =>
            {
                List<AircraftTrack> tracks = context.JSonParser.Read();
                Assert.IsNull(tracks, "Expected the Read method to return null after reading invalid JSON markup");
            });
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.NoJsonArrayFile, JsonStimuli.DataFolder)]
        public void NoJsonArrayFileResultsInEmptyList()
        {
            JsonStimulus stimulus = JsonStimuli.NoJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            AssertUtils.AssertNoThrow("Didn't expect an Exception when reading data which isn't a JSON array, but an object instead.", () =>
            {
                List<AircraftTrack> tracks = context.JSonParser.Read();
                Assert.IsNull(tracks, "Expected the Read method to return null after reading invalid JSON markup");
            });

        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoTrackIdFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoTrackId()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoTrackId;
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


        private JsonUnitTestContext ArrangeMockedJsonConnection(JsonStimulus stimulus)
        {
            JsonUnitTestContext context = new JsonUnitTestContext();
            context.ReaderMock.LoadStimulus(stimulus);
            return context;
        }

    }
}

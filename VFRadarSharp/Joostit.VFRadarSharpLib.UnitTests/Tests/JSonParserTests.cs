using Joostit.VFRadarSharpLib.UnitTests.JsonParsing;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib.Interfaces;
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
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "Expected to have one track in the NewUpdate event");
            });

            context.ReaderMock.DoMockedPoll();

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

            context.ReaderMock.DoMockedPoll();

            newUpdateAsserter.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.EmptyJsonArrayFile, JsonStimuli.DataFolder)]
        public void EmptyJsonArrayResultsInZeroTracks()
        {
            JsonStimulus stimulus = JsonStimuli.EmptyJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(true, e.IsSuccesfull, "Expected an empty JsonArray the create a succesfull update result");
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "There should be no track objects read from the empty JSON array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackCreatesSingleTrackInList()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "There exactly one track object red from the Json array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");

        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownJSonKeyFile, JsonStimuli.DataFolder)]
        public void SingleTrackWithUnknownJsonKeyCreatesSingleValidTrackInList()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackUnknownJSonKey;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "There exactly one track object red from the Json array");
                Assert.AreEqual<String>(stimulus.ExpectedTrack.Registration, e.Tracks[0].Registration, "Invalid registration when there's an invalid key in the Json object");

            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackRegistration()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "There exactly one track object red from the Json array");
                Assert.AreEqual<bool>(stimulus.ExpectedTrack.HasRegistration, e.Tracks[0].HasRegistration, "The AircraftTrack read from JSON should have a registration");
                Assert.AreEqual<String>(stimulus.ExpectedTrack.Registration, e.Tracks[0].Registration, "The AircraftTrack registration does not match that in the JSON Array");

            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoRegFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoRegistration()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoReg;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(stimulus.ExpectedTrack.HasRegistration, e.Tracks[0].HasRegistration, "The AircraftTrack read from JSON should not have a registration");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackTrackId()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTrack.TrackId, e.Tracks[0].TrackId, "The AircraftTrack TrackID does not match that in the JSON Array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackAirborneState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackAirborneState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<AirborneStates>(stimulus.ExpectedTrack.State, e.Tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackGroundStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackGroundState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackGroundState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<AirborneStates>(stimulus.ExpectedTrack.State, e.Tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackUnknownStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackUnknownState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackUnknownState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<AirborneStates>(stimulus.ExpectedTrack.State, e.Tracks[0].State, "The AircraftTrack State in the AircraftTrack object does not match that in the JSON Array");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackInvalidStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackInvalidState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackInvalidState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<AirborneStates>(stimulus.ExpectedTrack.State, e.Tracks[0].State, "The AircraftTrack State in the AircraftTrack object should be unknown if there's an invalid value in the Json");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoStateFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoState()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoState;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<AirborneStates>(stimulus.ExpectedTrack.State, e.Tracks[0].State, "The AircraftTrack State in the AircraftTrack object should be Unknown when no State is mentioned in Json");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.MultipleTracksFile, JsonStimuli.DataFolder)]
        public void ThreeJsonObjectsCreateThreeTracks()
        {
            JsonStimulus stimulus = JsonStimuli.MultipleTracks;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "Invalid number of returned tracks");

                for (int index = 0; index < e.Tracks.Count; index++)
                {
                    AssertCompleteTrackObject(stimulus.ExpectedTracks[index], e.Tracks[index], "Asserting track object with index " + index.ToString() + ": ");
                }
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.InvalidJsonMarkupFile, JsonStimuli.DataFolder)]
        public void InvalidJsonMarkupResultsInNullListWithoutException()
        {
            JsonStimulus stimulus = JsonStimuli.InvalidJsonMarkup;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.IsNull(e.Tracks, "Expected the Read method to return null after reading invalid JSON markup");
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "Expected the Success state to be false");
            });

            AssertUtils.AssertNoThrow("Didn't expect an Exception when trying to read invalid JSON Markup.", () =>
            {
                context.ReaderMock.DoMockedPoll();
            });

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.NoJsonArrayFile, JsonStimuli.DataFolder)]
        public void NoJsonArrayFileResultsInUnsuccessfulUpdate()
        {
            JsonStimulus stimulus = JsonStimuli.NoJsonArray;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "Expected the Success state to be false");
                Assert.IsNull(e.Tracks, "Expected the Read method to return null after reading invalid JSON markup");
            });

            AssertUtils.AssertNoThrow("Didn't expect an Exception when reading data which isn't a JSON array, but an object instead.", () =>
            {
                context.ReaderMock.DoMockedPoll();
            });

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        public void SurviveDataNullWithReadSuccessIndicated()
        {
            JsonStimulus stimulus = JsonStimuli.DataNullWithReadSuccess;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "Expected the Success state to be false");
                Assert.IsNull(e.Tracks, "Expected the Read method to return null when the input data is null");
            });

            AssertUtils.AssertNoThrow("Didn't expect an Exception when trying to read null data, although a dataRead success was indicated", () =>
            {
                context.ReaderMock.DoMockedPoll();
            });

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }

        [TestMethod]
        public void SurviveDataNullWithReadFailureIndicated()
        {
            JsonStimulus stimulus = JsonStimuli.DataNullWithReadFailure;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "Expected the Success state to be false");
                Assert.IsNull(e.Tracks, "Expected the Read method to return null when the input read event was not successfull");
            });

            AssertUtils.AssertNoThrow("Didn't expect an Exception when trying to read unsuccessfully marked data", () =>
            {
                context.ReaderMock.DoMockedPoll();
            });

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }

        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackAirborneStateFile, JsonStimuli.DataFolder)]
        public void SurviveValidDataWithReadFailureIndicated()
        {
            JsonStimulus stimulus = JsonStimuli.DataWithReadFailure;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccesfull, "Expected the Success state to be false");
                Assert.IsNull(e.Tracks, "Expected the Read method to return null, even when there was valid data.");
            });

            AssertUtils.AssertNoThrow("Didn't expect an Exception when trying to read read data with an IsSuccess=false indication", () =>
            {
                context.ReaderMock.DoMockedPoll();
            });

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
        }


        [TestMethod]
        [DeploymentItem(JsonStimuli.SingleTrackNoTrackIdFile, JsonStimuli.DataFolder)]
        public void SingleTrackNoTrackId()
        {
            JsonStimulus stimulus = JsonStimuli.SingleTrackNoTrackId;
            JsonUnitTestContext context = ArrangeMockedJsonConnection(stimulus);

            EventAssert<TrackUpdateEventArgs> newUpdateEventAssert = new EventAssert<TrackUpdateEventArgs>();
            newUpdateEventAssert.Attach(context.JSonParser, nameof(context.JSonParser.NewUpdate), 1, (s, e, n) =>
            {
                Assert.AreEqual<int>(stimulus.ExpectedTracks.Count, e.Tracks.Count, "There should not be a AircraftTrack object in the results, because it doesn't have a TrackID");
            });

            context.ReaderMock.DoMockedPoll();

            newUpdateEventAssert.AssertRaiseCount("Expected the NewUpdate event to be raised exactly one time");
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

using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib;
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
    public class TrackManagerTests
    {

        [TestMethod]
        public void VerifyNoUpdateSuccessAfterStartup()
        {
            TrackManagementTestContext context = Arrange();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be false at startup");
        }

        [TestMethod]
        public void VerifyNoTracksAfterStartup()
        {
            TrackManagementTestContext context = Arrange();
            Assert.AreEqual<int>(0, context.Manager.Count, "Expected an empty track list at startup");
        }


        [TestMethod]
        public void SuccessfullEmptyUpdateSetsSuccessfull()
        {
            TrackManagementTestContext context = Arrange(new SuccessfulNoTracks());

            context.DoNextStimulus();
            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after an empty but successfull update");
        }

        [TestMethod]
        public void UnsuccessfullEmptyUpdateStaysNotSuccessfullAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new UnsuccessfulNoTracks());

            context.DoNextStimulus();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be false after a unsuccesfull first update");
        }

        [TestMethod]
        public void SingleTrackUpdateIsAddedToTracksAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after adding a single track");
            Assert.AreEqual<int>(1, context.Manager.Count, "Expected to have one track in the Tracks List after adding a single track update");

            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by its trackID");

            Assert.AreEqual<int>(context.LastStimulus.SingleTrack.TrackId, newlyAdded.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");
        }

        [TestMethod]
        public void SingleTrackUpdatedTwiceShouldRemainUnchanged()
        {
            TrackManagementTestContext context = Arrange(new SingleTrackTwice());

            EventAssert<TrackEventArgs> NewTrackEvent = new EventAssert<TrackEventArgs>();

            // Only expect the Add event to be called once
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();
            
            // Here the second update is given.
            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after adding a single track");
            Assert.AreEqual<int>(1, context.Manager.Count, "Expected to have one track in the Tracks List after adding a single track update");

            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by its trackID");

            Assert.AreEqual<int>(context.LastStimulus.SingleTrack.TrackId, newlyAdded.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");

            NewTrackEvent.AssertRaiseCount("Unextected event count after giving the same update twice");
        }

        [TestMethod]
        public void SingleTrackUpdatedStateShoudUpdateState()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithStateUpdate());

            EventAssert<TrackEventArgs> NewTrackEvent = new EventAssert<TrackEventArgs>();
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the added track from the event args");
                Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, e.Track.State, "Unexpected track state after adding");
            });

            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the updated track from the event args");
                Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, e.Track.State, "Unexpected track state after changing");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();
            
            // Update the state
            context.DoNextStimulus();

            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the updated track by it s trackID");
            Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");

            NewTrackEvent.AssertRaiseCount("Unextected event count after giving the same update twice");
        }


        [TestMethod]
        public void TestSingleTrackAddedAndRemoved()
        {
            TrackManagementTestContext context = Arrange(new SingleTrackAddedAndRemoved());

            EventAssert<TrackEventArgs> NewTrackEvent = new EventAssert<TrackEventArgs>();

            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);

            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 1, (s, e, n) =>
            { 
                Assert.IsNotNull(e.Track, "Expected to get the added track from the event args");
                Assert.AreEqual<int>(SingleTrackAddedAndRemoved.RemovedTrackId, e.Track.TrackId, "Unexpected trackId in the removed Track object");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Remove the track
            context.DoNextStimulus();

            Assert.AreEqual<int>(0, context.Manager.Count, "Expected zero Tracks ");

            NewTrackEvent.AssertRaiseCount("Unexpected event count after adding a track, and then removing it");
        }


        [TestMethod]
        public void SingleTrackUpdatedRegistrationShoudUpdateRegistration()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithRegistrationUpdate());

            EventAssert<TrackEventArgs> NewTrackEvent = new EventAssert<TrackEventArgs>();
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");
                Assert.AreEqual<String>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "Unexpected track registration after adding");
            });

            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");
                Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "Unexpected track registration after changing");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Update the registration
            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after updating a single track");
            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the track by it s trackID");

            Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            NewTrackEvent.AssertRaiseCount("Unextected event count after giving the same update twice");
        }


        [TestMethod]
        public void SingleNewTrackUpdateRaisedTrackAddedEvent()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            EventAssert<TrackEventArgs> NewTrackEvent = new EventAssert<TrackEventArgs>();
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");

                Assert.AreEqual<int>(context.LastStimulus.SingleTrack.TrackId, e.Track.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
                Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "The Registration in the Tracked aircraft does not match that in the update");
                Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, e.Track.State, "The State in the Tracked aircraft does not match that in the update");
            });
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);
            NewTrackEvent.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);

            context.DoNextStimulus();
            NewTrackEvent.AssertRaiseCount("Expected the event to be called exactly one time after adding a new track");
        }

        [TestMethod]
        public void SingleNewTrackUpdateShouldRaiseEvent()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after adding a single track");
            Assert.AreEqual<int>(1, context.Manager.Count, "Expected to have one track in the Tracks List after adding a single track update");

            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by its trackID");

            Assert.AreEqual<int>(context.LastStimulus.SingleTrack.TrackId, newlyAdded.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");
        }


        private TrackManagementTestContext Arrange()
        {
            return Arrange(new EmptyScenario());
        }

        private TrackManagementTestContext Arrange(TrackUpdateScenario scenario)
        {
            TrackUpdateProviderMock mockedUpdateProvider = new TrackUpdateProviderMock();
            TrackManager manager = new TrackManager(mockedUpdateProvider);

            TrackManagementTestContext context = new TrackManagementTestContext()
            {
                Scenario = scenario,
                Manager = manager,
                UpdateProviderMock = mockedUpdateProvider,
            };

            return context;
        }


    }
}

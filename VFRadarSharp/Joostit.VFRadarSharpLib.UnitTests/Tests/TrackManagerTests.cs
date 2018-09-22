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
        public void SuccessfulEmptyUpdateSetsSuccessfull()
        {
            TrackManagementTestContext context = Arrange(new SuccessfulNoTracks());
            EventAssert<UpdateStateEventArgs> successEventAsserter = new EventAssert<UpdateStateEventArgs>();
            successEventAsserter.Attach(context.Manager, nameof(context.Manager.ConnectionStateChanged), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(true, e.IsSuccess, "Expected succeess to be true in the EventArgs");
            });

            context.DoNextStimulus();
            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after an empty but successfull update");
            successEventAsserter.AssertRaiseCount("Unexpected number of events");
        }

        [TestMethod]
        public void SuccessfulEmptyUpdateRaisesUpdateSuccessEvent()
        {
            TrackManagementTestContext context = Arrange(new SuccessfulNoTracks());
            EventAssert<UpdateStateEventArgs> successEventAsserter = new EventAssert<UpdateStateEventArgs>();
            successEventAsserter.Attach(context.Manager, nameof(context.Manager.ConnectionStateChanged), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(true, e.IsSuccess, "Expected succeess to be true in the EventArgs");
            });

            context.DoNextStimulus();
            successEventAsserter.AssertRaiseCount("Unexpected number of events");
        }

        [TestMethod]
        public void UnsuccessfulEmptyUpdateStaysNotSuccessfullAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new UnsuccessfulNoTracks());
            EventAssert<UpdateStateEventArgs> successEventAsserter = new EventAssert<UpdateStateEventArgs>();
            successEventAsserter.Attach(context.Manager, nameof(context.Manager.ConnectionStateChanged), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccess, "Expected succeess to be false in the EventArgs");
            });

            context.DoNextStimulus();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be false after a unsuccesfull first update");
            successEventAsserter.AssertRaiseCount("Expected the UpdateSuccessChanged event to be raised once when the first update is a failure");
        }

        [TestMethod]
        public void UnsuccessfulEmptyUpdateRaisesNotSuccessEventAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new UnsuccessfulNoTracks());
            EventAssert<UpdateStateEventArgs> successEventAsserter = new EventAssert<UpdateStateEventArgs>();
            successEventAsserter.Attach(context.Manager, nameof(context.Manager.ConnectionStateChanged), 1, (s, e, n) =>
            {
                Assert.AreEqual<bool>(false, e.IsSuccess, "Expected succeess to be false in the EventArgs");
            });

            context.DoNextStimulus();
            successEventAsserter.AssertRaiseCount("Expected the UpdateSuccessChanged event to be raised once when the first update is a failure");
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

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();

            // Only expect the Add event to be called once
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);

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

            EventAsserter.AssertRaiseCount("Unexpected event count after giving the same update twice");
        }

        [TestMethod]
        public void TestTrackPropertiesForAddingSingleTrack()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());
            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.Registration, "The trackproperties should have Registration set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.TrackId, "The trackproperties should have TrackId set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.State, "The trackproperties should have State set");
            });

            context.DoNextStimulus();

            EventAsserter.AssertRaiseCount("Unexpected event count");
        }

        [TestMethod]
        public void TestTrackPropertiesForUpdatingState()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithStateUpdate());
            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.Registration, "The trackproperties should have Registration set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.TrackId, "The trackproperties should have TrackId set");
                AssertUtils.AssertNotHasFlag(e.Properties, TrackProperties.State, "The trackproperties shouldn't have State set");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                AssertUtils.AssertNotHasFlag(e.Properties, TrackProperties.Registration, "The updated trackproperties shouldn't have Registration set");
                AssertUtils.AssertNotHasFlag(e.Properties, TrackProperties.TrackId, "The updated trackproperties shouldn't have TrackId set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.State, "The updated trackproperties should have State set");
            });

            // First add the track
            context.DoNextStimulus();

            // Then update its state
            context.DoNextStimulus();

            EventAsserter.AssertRaiseCount("Unexpected event count after giving the same update twice");
        }

        [TestMethod]
        public void TestTrackPropertiesForUpdatingRegistration()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithRegistrationUpdate());
            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                AssertUtils.AssertNotHasFlag(e.Properties, TrackProperties.Registration, "The trackproperties shouldn't have Registration set");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.Registration, "The updated trackproperties should have Registration set");
            });

            // First add the track
            context.DoNextStimulus();

            // Then update its state
            context.DoNextStimulus();

            EventAsserter.AssertRaiseCount("Unexpected event count after giving the same update twice");
        }

        [TestMethod]
        public void SingleTrackUpdatedStateShoudUpdateState()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithStateUpdate());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the added track from the event args");
                Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, e.Track.State, "Unexpected track state after adding");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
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

            EventAsserter.AssertRaiseCount("Unexpected event count");
        }



        [TestMethod]
        public void TestPreviousTrackStateIsValidWhenAddingAndUpdatingAndRemovingTrack()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithUpdateThenRemoved());
            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
           
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the added track from the event args");
                Assert.IsNull(e.TrackBeforeUpdate, "There shouldn't be a previous track state in the case of a newly added track");
                Assert.AreEqual<AirborneStates>(SingleTrack_WithUpdateThenRemoved.FirstState, e.Track.State, "Unexpected Track state after adding");
                Assert.AreEqual<string>(SingleTrack_WithUpdateThenRemoved.FirstRegistration, e.Track.Registration, "Unexpected track registration after adding");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the updated track from the event args");
                Assert.IsNotNull(e.TrackBeforeUpdate, "Expected to have a valid Previous state track object after an update");
                Assert.AreEqual<AirborneStates>(SingleTrack_WithUpdateThenRemoved.SecondState, e.Track.State, "Unexpected track state after changing");
                Assert.AreEqual<AirborneStates>(SingleTrack_WithUpdateThenRemoved.FirstState, e.TrackBeforeUpdate.State, "Unexpected previous track state after changing");

                Assert.AreEqual<string>(SingleTrack_WithUpdateThenRemoved.SecondRegistration, e.Track.Registration, "Unexpected track registration after changing");
                Assert.AreEqual<string>(SingleTrack_WithUpdateThenRemoved.FirstRegistration, e.TrackBeforeUpdate.Registration, "Unexpected previous track registration after changing");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the removed track from the event args");
                Assert.IsNull(e.TrackBeforeUpdate, "There shouldn't be a previous track state in the case of a removed track");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Update the state
            context.DoNextStimulus();

            // Remove the track
            context.DoNextStimulus();

            EventAsserter.AssertRaiseCount("Unexpected event count");
        }



        [TestMethod]
        public void TestSingleTrackAddedAndRemoved()
        {
            TrackManagementTestContext context = Arrange(new SingleTrackAddedAndRemoved());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the added track from the event args");
                Assert.AreEqual<int>(SingleTrackAddedAndRemoved.RemovedTrackId, e.Track.TrackId, "Unexpected trackId in the removed Track object");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Remove the track
            context.DoNextStimulus();

            Assert.AreEqual<int>(0, context.Manager.Count, "Expected zero Tracks ");

            EventAsserter.AssertRaiseCount("Unexpected event count after adding a track, and then removing it");
        }

        [TestMethod]
        public void TestTrackPropertiesForRemovedEvent()
        {
            TrackManagementTestContext context = Arrange(new SingleTrackAddedAndRemoved());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 1, (s, e, n) =>
            {
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.Registration, "The trackproperties should have Registration set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.TrackId, "The trackproperties should have TrackId set");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.State, "The trackproperties should have State set");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Remove the track
            context.DoNextStimulus();

            EventAsserter.AssertRaiseCount("Unexpected event count after adding a track, and then removing it");
        }

        [TestMethod]
        public void TestMultiTracksAdded_RemovedAfterUpdateError()
        {
            TrackManagementTestContext context = Arrange(new MultiTracks_ThenUpdateFailure());

            EventAssert<UpdateStateEventArgs> successEventAsserter = new EventAssert<UpdateStateEventArgs>();
            successEventAsserter.Attach(context.Manager, nameof(context.Manager.ConnectionStateChanged), 2);

            EventAssert<TrackEventArgs> tracksEventAsserter = new EventAssert<TrackEventArgs>();
            tracksEventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 5);
            tracksEventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);
            tracksEventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 5);

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();
            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the first update to be successful");
            Assert.AreEqual<int>(context.LastStimulus.Tracks.Count, context.Manager.Count, "Unexpected number of tracks by TrackId");
            Assert.AreEqual<int>(4, context.Manager.RegistrationsCount, "Unexpected number of tracks by registration");

            // Remove the track
            context.DoNextStimulus();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the first update to be unsuccessful");
            Assert.AreEqual<int>(0, context.Manager.Count, "Expected zero Tracks by TrackId");
            Assert.AreEqual<int>(0, context.Manager.RegistrationsCount, "Expected zero Tracks by registration");

            tracksEventAsserter.AssertRaiseCount("Unexpected event count after adding a a number of tracks and having an update failure");
            successEventAsserter.AssertRaiseCount("Unexpected number of success change event");
        }

        [TestMethod]
        public void SingleTrackUpdatedRegistrationShouldUpdateRegistration()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_WithRegistrationUpdate());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");
                Assert.AreEqual<String>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "Unexpected track registration after adding");
                AssertUtils.AssertNotHasFlag(e.Properties, TrackProperties.Registration, "The track shouldn't have a registration at first");
            });

            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");
                Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "Unexpected track registration after changing");
                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.Registration, "Expected the updated properties to include its registration");
            });

            // Adding of the first Track is tested by another unit test, so it's omitted here
            context.DoNextStimulus();

            // Update the registration
            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after updating a single track");
            AircraftTrack newlyAdded = context.Manager[context.LastStimulus.SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the track by it s trackID");

            Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            EventAsserter.AssertRaiseCount("Unexpected event count");
        }

        [TestMethod]
        public void TestGetterByRegistration()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack_UpdateRegistrationAndRemove());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 1);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 4);

            // Add and aircraft without registration
            context.DoNextStimulus();
            Assert.AreEqual<int>(0, context.Manager.RegistrationsCount, "There shouldn't be any tracks by their registration");

            // Update to a valid registration 
            context.DoNextStimulus();
            Assert.AreEqual<int>(1, context.Manager.RegistrationsCount, "There should be a single track by its registration");
            AircraftTrack trackByReg = context.Manager[context.LastStimulus.SingleTrack.Registration];
            Assert.IsNotNull(trackByReg, "The Track should be retrievable by its new registration");

            // Update to a new valid registration 
            context.DoNextStimulus();
            Assert.AreEqual<int>(1, context.Manager.RegistrationsCount, "There should be a single track by its registration");
            trackByReg = context.Manager[context.LastStimulus.SingleTrack.Registration];
            Assert.IsNotNull(trackByReg, "The Track should be retrievable by its new registration");

            // Update to a new, but invalid registration 
            string previousRegistration = context.LastStimulus.SingleTrack.Registration;
            context.DoNextStimulus();
            Assert.AreEqual<int>(0, context.Manager.RegistrationsCount, "There should be no tracks by their registration");
            trackByReg = context.Manager[previousRegistration];
            Assert.IsNull(trackByReg, "The Track should not be retrievable by its old registration");

            // Attach a new valid registration again.
            context.DoNextStimulus();
            Assert.AreEqual<int>(1, context.Manager.RegistrationsCount, "There should be a single track by its registration");

            context.DoNextStimulus();
            Assert.AreEqual<int>(0, context.Manager.RegistrationsCount, "There no tracks by their registration");
            Assert.AreEqual<int>(0, context.Manager.Count, "There no tracks by their TrackId");

            EventAsserter.AssertRaiseCount("Unexpected event count while testing repeated updates of the registration of a track and removing it");
        }

        [TestMethod]
        public void SingleNewTrackUpdateRaisedTrackAddedEvent()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            EventAssert<TrackEventArgs> EventAsserter = new EventAssert<TrackEventArgs>();
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackAdded), 1, (s, e, n) =>
            {
                Assert.IsNotNull(e.Track, "Expected to get the newly added track by its trackID");

                Assert.AreEqual<int>(context.LastStimulus.SingleTrack.TrackId, e.Track.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
                Assert.AreEqual<string>(context.LastStimulus.SingleTrack.Registration, e.Track.Registration, "The Registration in the Tracked aircraft does not match that in the update");
                Assert.AreEqual<AirborneStates>(context.LastStimulus.SingleTrack.State, e.Track.State, "The State in the Tracked aircraft does not match that in the update");

                AssertUtils.AssertHasFlag(e.Properties, TrackProperties.All, "Expected all properties to be updated from for this newly added aircraft");
            });
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackUpdated), 0);
            EventAsserter.Attach(context.Manager, nameof(context.Manager.TrackRemoved), 0);

            context.DoNextStimulus();
            EventAsserter.AssertRaiseCount("Expected the event to be called exactly one time after adding a new track");
        }

        [TestMethod]
        public void SingleNewTrackUpdateShouldBeAddedByTrackId()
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
        public void TrackShouldBeRetrievableByLowerCaseAndNoDashRegistration()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            context.DoNextStimulus();

            AircraftTrack newlyAdded = context.Manager[SingleTrack.Registration_LowerCase];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by its lower case registration");

            newlyAdded = context.Manager[SingleTrack.Registration_NoDash];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by its registration without the dash");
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

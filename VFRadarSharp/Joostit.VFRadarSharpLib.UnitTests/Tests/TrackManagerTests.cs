using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios;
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
        public void SuccessfullNoTracksUpdateSetsSuccessfull()
        {
            TrackManagementTestContext context = Arrange(new SuccessfulNoTracks());

            context.DoNextStimulus();
            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after an empty but successfull update");
        }

        [TestMethod]
        public void UnsuccessfullNoTracksUpdateKeepsNotSuccessfullAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new UnsuccessfulNoTracks());

            context.DoNextStimulus();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be false after a unsuccesfull first update");
        }

        [TestMethod]
        public void SingleTrackUpdateIsAddedAfterStartup()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after adding a single track");
            Assert.AreEqual<int>(1, context.Manager.Count, "Expected to have one track in the Tracks List after adding a single track update");

            AircraftTrack newlyAdded = context.Manager[SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by it s trackID");

            Assert.AreEqual<int>(SingleTrack.TrackId, newlyAdded.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<string>(SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<AirborneStates>(SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");
        }

        [TestMethod]
        public void SingleNewTrackUpdateShouldRaiseEvent()
        {
            TrackManagementTestContext context = Arrange(new SingleTrack());

            context.DoNextStimulus();

            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after adding a single track");
            Assert.AreEqual<int>(1, context.Manager.Count, "Expected to have one track in the Tracks List after adding a single track update");

            AircraftTrack newlyAdded = context.Manager[SingleTrack.TrackId];
            Assert.IsNotNull(newlyAdded, "Expected to get the newly added track by it s trackID");

            Assert.AreEqual<int>(SingleTrack.TrackId, newlyAdded.TrackId, "The TrackID in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<string>(SingleTrack.Registration, newlyAdded.Registration, "The Registration in the Tracked aircraft does not match that in the update");
            Assert.AreEqual<AirborneStates>(SingleTrack.State, newlyAdded.State, "The State in the Tracked aircraft does not match that in the update");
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

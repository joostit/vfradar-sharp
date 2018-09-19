using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement;
using Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios;
using JoostIT.VFRadarSharpLib;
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
        public void VerifyNoUpdateSuccessAfterInitialization()
        {
            TrackManagementTestContext context = Arrange();
            Assert.AreEqual<bool>(false, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be false at startup");
        }

        [TestMethod]
        public void VerifyNoTracksAfterInitialization()
        {
            TrackManagementTestContext context = Arrange();
            Assert.AreEqual<int>(0, context.Manager.Count, "Expected an empty track list at startup");
        }


        [TestMethod]
        public void SuccessfullNoTracksUpdateIsSuccessfull()
        {
            TrackManagementTestContext context = Arrange(new SuccessfullNoTracks());

            context.DoNextStimulus();
            Assert.AreEqual<bool>(true, context.Manager.UpdateSuccess, "Expected the UpdateSuccess to be true after an empty but successfull update");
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

using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement
{
    public class TrackManagementTestContext
    {
        public TrackUpdateScenario Scenario { get; set; }
        public TrackManager Manager { get; set; }
        public TrackUpdateProviderMock UpdateProviderMock { get; set; }

        public TrackUpdateStimulus LastStimulus
        {
            get
            {
                return Scenario.GetLastStimulus();
            }
        }

        public string LastStimulusDescription { get; private set; }
        public void DoNextStimulus()
        {
            TrackUpdateStimulus nextStimulus = Scenario.Next();
            LastStimulusDescription = nextStimulus.Description;
            UpdateProviderMock.RaiseNewUpdate(nextStimulus);
        }

    }
}

using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class UnsuccessfulNoTracks : TrackUpdateScenario
    {
        protected override void FillScenario()
        {
            AddStep(new TrackUpdateStimulus()
            {
                Description = "Unsuccessful empty update",
                IsSuccess = false,
                Tracks = new List<AircraftTrack>(),
            });
        }
    }
}

using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SuccessfullNoTracks : TrackUpdateScenario
    {
        protected override void FillScenario()
        {
            AddStep(new TrackUpdateStimulus()
            {
                Description = "Empty update",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>(),
            });
        }
    }
}

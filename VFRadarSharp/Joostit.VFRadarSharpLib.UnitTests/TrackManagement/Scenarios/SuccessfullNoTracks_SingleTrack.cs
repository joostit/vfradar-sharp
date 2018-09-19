using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SuccessfullNoTracks_SingleTrack : TrackUpdateScenario
    {
        protected override void FillScenario()
        {
            AddStep(new TrackUpdateStimulus()
            {
                Description = "Empty update",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>(),
            });


            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = 123,
                        Registration = "PH-ABC",
                        State = AirborneStates.Airborne,
                    }
                },
            });
        }
    }
}

using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SingleTrackTwice : TrackUpdateScenario
    {

        private const int TrackId = 123;
        private const string Registration = "PH-ABC";
        private const AirborneStates State = AirborneStates.Airborne;

        protected override void FillScenario()
        {
            AircraftTrack singleAircraft = new AircraftTrack()
            {
                TrackId = TrackId,
                Registration = Registration,
                State = State,
            };

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track, first time",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    singleAircraft
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track, second time",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    singleAircraft
                },
            });
        }
    }
}

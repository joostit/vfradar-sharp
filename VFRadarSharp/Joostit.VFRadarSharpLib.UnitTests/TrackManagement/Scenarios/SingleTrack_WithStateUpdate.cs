using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SingleTrack_WithStateUpdate : TrackUpdateScenario
    {

        private const int TrackId = 123;
        private const string Registration = "PH-ABC";
        private const AirborneStates FirstState = AirborneStates.Unknown;
        private const AirborneStates SecondState = AirborneStates.Airborne;

        protected override void FillScenario()
        {
            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track without state",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration,
                        State = FirstState,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update with changed State",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration,
                        State = SecondState,
                    }
                },
            });
        }
    }
}

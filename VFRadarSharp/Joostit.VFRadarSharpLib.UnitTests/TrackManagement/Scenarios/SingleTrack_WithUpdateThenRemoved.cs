using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SingleTrack_WithUpdateThenRemoved : TrackUpdateScenario
    {

        private const int TrackId = 123;
        public const string FirstRegistration = "PH-ABC";
        public const string SecondRegistration = "PH-DEF";
        public const AirborneStates FirstState = AirborneStates.Unknown;
        public const AirborneStates SecondState = AirborneStates.Airborne;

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
                        Registration = FirstRegistration,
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
                        Registration = SecondRegistration,
                        State = SecondState,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Track removed",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {

                },
            });
        }
    }
}

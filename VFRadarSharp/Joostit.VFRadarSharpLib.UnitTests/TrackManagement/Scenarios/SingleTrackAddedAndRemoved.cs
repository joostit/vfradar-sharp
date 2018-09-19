using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SingleTrackAddedAndRemoved : TrackUpdateScenario
    {

        public const int RemovedTrackId = TrackId;

        private const int TrackId = 123;
        private const string Registration = "PH-ABC";
        private const AirborneStates State = AirborneStates.Airborne;

        protected override void FillScenario()
        {

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track, first time",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration,
                        State = AirborneStates.Ground,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track, second time",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    
                },
            });
        }
    }
}

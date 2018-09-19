using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class SingleTrack_UpdateRegistrationAndRemove : TrackUpdateScenario
    {

        private const int TrackId = 123;
        private const string Registration0 = null;
        private const string Registration1 = "PH-ABC";
        private const string Registration2 = "PH-DEF";
        private const string Registration3 = null;
        private const string Registration4 = "PH-GHI";
        private const AirborneStates State = AirborneStates.Airborne;

        protected override void FillScenario()
        {
            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track without registration",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration0,
                        State = State,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update with PH-ABC Registration",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration1,
                        State = State,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update with PH-DEF Registration",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration2,
                        State = State,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update without Registration",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration3,
                        State = State,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update with PH-GHI Registration",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = TrackId,
                        Registration = Registration4,
                        State = State,
                    }
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Update without aircraft",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    // Empty
                },
            });
        }
    }
}

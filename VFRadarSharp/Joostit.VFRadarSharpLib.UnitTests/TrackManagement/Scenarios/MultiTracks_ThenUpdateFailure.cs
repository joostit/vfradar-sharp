using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class MultiTracks_ThenUpdateFailure : TrackUpdateScenario
    {

        protected override void FillScenario()
        {

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Add multiple tracks",
                IsSuccess = true,
                Tracks = new List<AircraftTrack>()
                {
                    new AircraftTrack()
                    {
                        TrackId = 1,
                        Registration = "PH-ABC",
                        State = AirborneStates.Ground,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 78,
                        Registration = "PH-ABD",
                        State = AirborneStates.Ground,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 234,
                        Registration = "PH-ABE",
                    },

                    new AircraftTrack()
                    {
                        TrackId = 66,
                        State = AirborneStates.Airborne,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 24,
                        Registration = "PH-ABZ",
                        State = AirborneStates.Airborne,
                    },
                },
            });

            AddStep(new TrackUpdateStimulus()
            {
                Description = "Single track, second time",
                IsSuccess = false,
                Tracks = new List<AircraftTrack>()
                {

                    // Intentionally leave the tracks in the collection even though we have an update failure

                    new AircraftTrack()
                    {
                        TrackId = 1,
                        Registration = "PH-ABC",
                        State = AirborneStates.Ground,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 78,
                        Registration = "PH-ABD",
                        State = AirborneStates.Ground,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 234,
                        Registration = "PH-ABE",
                    },

                    new AircraftTrack()
                    {
                        TrackId = 66,
                        State = AirborneStates.Airborne,
                    },

                    new AircraftTrack()
                    {
                        TrackId = 24,
                        Registration = "PH-ABZ",
                        State = AirborneStates.Airborne,
                    },
                },
            });
        }
    }
}

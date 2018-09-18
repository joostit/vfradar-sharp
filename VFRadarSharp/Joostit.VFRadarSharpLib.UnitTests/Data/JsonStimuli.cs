using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Data
{

    /// <summary>
    /// Defines all test data and stimuli for JSON tests. Unfortunately the file names should be defines as const to be usable as
    /// parameters in the DeploymentItem attributes
    /// </summary>
    public static class JsonStimuli
    {
        public const string EmptyJsonArrayFile = @"Data\EmptyJsonArray.json";
        public static readonly TestStimulus EmptyJsonArray = new TestStimulus(EmptyJsonArrayFile);

        public const string SingleTrackAirborneStateFile = @"Data\SingleTrackAirborne.json";
        public static readonly TestStimulus SingleTrackAirborneState = new TestStimulus(SingleTrackAirborneStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackUnknownJSonKeyFile = @"Data\SingleTrackUnknownJsonKey.json";
        public static readonly TestStimulus SingleTrackUnknownJSonKey = new TestStimulus(SingleTrackUnknownJSonKeyFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };


        public const string SingleTrackNoRegFile = @"Data\SingleTrackNoReg.json";
        public static readonly TestStimulus SingleTrackNoReg = new TestStimulus(SingleTrackNoRegFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackGroundStateFile = @"Data\SingleTrackGround.json";
        public static readonly TestStimulus SingleTrackGroundState = new TestStimulus(SingleTrackGroundStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Ground
            }
        };

        public const string SingleTrackUnknownStateFile = @"Data\SingleTrackUnknown.json";
        public static readonly TestStimulus SingleTrackUnknownState = new TestStimulus(SingleTrackUnknownStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };

        public const string SingleTrackNoStateFile = @"Data\SingleTrackNoState.json";
        public static readonly TestStimulus SingleTrackNoState = new TestStimulus(SingleTrackNoStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };


       
        // This test results in no tracks being read, since a trackId is mandatory
        public const string SingleTrackNoTrackIdFile = @"Data\SingleTrackNoTrackId.json";
        public static readonly TestStimulus SingleTrackNoTrackId = new TestStimulus(SingleTrackNoTrackIdFile);

        public const string InvalidJsonMarkupFile = @"Data\InvalidJsonMarkup.json";
        public static readonly TestStimulus InvalidJsonMarkup = new TestStimulus(InvalidJsonMarkupFile);

        public const string NoJsonArrayFile = @"Data\NoJsonArray.json";
        public static readonly TestStimulus NoJsonArray = new TestStimulus(NoJsonArrayFile);

        public const string MultipleTracksFile = @"Data\MultipleTracks.json";
        public static readonly TestStimulus MultipleTracks = new TestStimulus(MultipleTracksFile)
        {
            ExpectedResults = new List<AircraftTrack>()
            {
                new AircraftTrack()
                {
                    TrackId = 325,
                    State = AirborneStates.Unknown
                },
                new AircraftTrack()
                {
                    TrackId = 322,
                    Registration = "D-KAJD",
                    State = AirborneStates.Airborne
                },
                new AircraftTrack()
                {
                    TrackId = 1467,
                    Registration = "D-KFBD",
                    State = AirborneStates.Ground
                },
            }
        };
    }
}

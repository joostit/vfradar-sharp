using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.JsonParsing
{

    /// <summary>
    /// Defines all test data and stimuli for JSON tests. Unfortunately the file names should be defines as const to be usable as
    /// parameters in the DeploymentItem attributes
    /// </summary>
    public static class JsonStimuli
    {
        public const string DataFolder = @"JsonParsing\Data\";

        public const string EmptyJsonArrayFile = DataFolder + @"EmptyJsonArray.json";
        public static readonly JsonStimulus EmptyJsonArray = new JsonStimulus(EmptyJsonArrayFile);

        public static readonly JsonStimulus DataNullWithReadSuccess = new JsonStimulus(null);
        public static readonly JsonStimulus DataNullWithReadFailure = new JsonStimulus(null, false);

        public static readonly JsonStimulus DataWithReadFailure = new JsonStimulus(SingleTrackAirborneStateFile)
        {
            SuccessStateStimulus = false,
        };


        public const string SingleTrackAirborneStateFile = DataFolder + @"SingleTrackAirborneState.json";
        public static readonly JsonStimulus SingleTrackAirborneState = new JsonStimulus(SingleTrackAirborneStateFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackUnknownJSonKeyFile = DataFolder + @"SingleTrackUnknownJsonKey.json";
        public static readonly JsonStimulus SingleTrackUnknownJSonKey = new JsonStimulus(SingleTrackUnknownJSonKeyFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };


        public const string SingleTrackNoRegFile = DataFolder + @"SingleTrackNoReg.json";
        public static readonly JsonStimulus SingleTrackNoReg = new JsonStimulus(SingleTrackNoRegFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackGroundStateFile = DataFolder + @"SingleTrackGroundState.json";
        public static readonly JsonStimulus SingleTrackGroundState = new JsonStimulus(SingleTrackGroundStateFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Ground
            }
        };

        public const string SingleTrackUnknownStateFile = DataFolder + @"SingleTrackUnknownState.json";
        public static readonly JsonStimulus SingleTrackUnknownState = new JsonStimulus(SingleTrackUnknownStateFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };

        public const string SingleTrackInvalidStateFile = DataFolder + @"SingleTrackInvalidState.json";
        public static readonly JsonStimulus SingleTrackInvalidState = new JsonStimulus(SingleTrackInvalidStateFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };

        public const string SingleTrackNoStateFile = DataFolder + @"SingleTrackNoState.json";
        public static readonly JsonStimulus SingleTrackNoState = new JsonStimulus(SingleTrackNoStateFile)
        {
            SuccessStateStimulus = true,
            ExpectedTrack = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };


       
        // This test results in no tracks being read, since a trackId is mandatory
        public const string SingleTrackNoTrackIdFile = DataFolder + @"SingleTrackNoTrackId.json";
        public static readonly JsonStimulus SingleTrackNoTrackId = new JsonStimulus(SingleTrackNoTrackIdFile);

        public const string InvalidJsonMarkupFile = DataFolder + @"InvalidJsonMarkup.json";
        public static readonly JsonStimulus InvalidJsonMarkup = new JsonStimulus(InvalidJsonMarkupFile);

        public const string NoJsonArrayFile = DataFolder + @"NoJsonArray.json";
        public static readonly JsonStimulus NoJsonArray = new JsonStimulus(NoJsonArrayFile);

        public const string MultipleTracksFile = DataFolder + @"MultipleTracks.json";
        public static readonly JsonStimulus MultipleTracks = new JsonStimulus(MultipleTracksFile)
        {
            ExpectedTracks = new List<AircraftTrack>()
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

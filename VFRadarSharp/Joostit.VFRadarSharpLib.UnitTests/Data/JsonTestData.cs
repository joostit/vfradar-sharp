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
    public static class JsonTestData
    {
        public const string EmptyJsonArrayFile = @"Data\EmptyJsonArray.json";
        public static readonly ParserTestData EmptyJsonArray = new ParserTestData(EmptyJsonArrayFile);

        public const string SingleTrackAirborneStateFile = @"Data\SingleTrackAirborne.json";
        public static readonly ParserTestData SingleTrackAirborneState = new ParserTestData(SingleTrackAirborneStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackUnknownJSonKeyFile = @"Data\SingleTrackUnknownJsonKey.json";
        public static readonly ParserTestData SingleTrackUnknownJSonKey = new ParserTestData(SingleTrackUnknownJSonKeyFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Airborne
            }
        };


        public const string SingleTrackNoRegFile = @"Data\SingleTrackNoReg.json";
        public static readonly ParserTestData SingleTrackNoReg = new ParserTestData(SingleTrackNoRegFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                State = AirborneStates.Airborne
            }
        };

        public const string SingleTrackGroundStateFile = @"Data\SingleTrackGround.json";
        public static readonly ParserTestData SingleTrackGroundState = new ParserTestData(SingleTrackGroundStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Ground
            }
        };

        public const string SingleTrackUnknownStateFile = @"Data\SingleTrackUnknown.json";
        public static readonly ParserTestData SingleTrackUnknownState = new ParserTestData(SingleTrackUnknownStateFile)
        {
            ExpectedResult = new AircraftTrack()
            {
                TrackId = 46242,
                Registration = "D-KFJD",
                State = AirborneStates.Unknown
            }
        };

        public const string SingleTrackNoStateFile = @"Data\SingleTrackNoState.json";
        public static readonly ParserTestData SingleTrackNoState = new ParserTestData(SingleTrackNoStateFile)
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
        public static readonly ParserTestData SingleTrackNoTrackId = new ParserTestData(SingleTrackNoTrackIdFile);

        public const string InvalidJsonMarkupFile = @"Data\InvalidJsonMarkup.json";
        public static readonly ParserTestData InvalidJsonMarkup = new ParserTestData(InvalidJsonMarkupFile);

        public const string NoJsonArrayFile = @"Data\NoJsonArray.json";
        public static readonly ParserTestData NoJsonArray = new ParserTestData(NoJsonArrayFile);
    }
}

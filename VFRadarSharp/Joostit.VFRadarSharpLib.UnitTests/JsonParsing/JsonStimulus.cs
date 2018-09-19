using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using JoostIT.VFRadarSharpLib.Tracking;

namespace Joostit.VFRadarSharpLib.UnitTests.JsonParsing
{
    public class JsonStimulus
    {
        public String InputFile { get; private set; }
        public List<AircraftTrack> ExpectedTracks { get; set; }
        public bool SuccessStateStimulus { get; set; }

        public AircraftTrack ExpectedTrack
        {
            get
            {
                Assert.AreEqual<int>(1, ExpectedTracks.Count, "Expected to have exactly one track in the list");
                return ExpectedTracks[0];
            }
            set
            {
                this.ExpectedTracks = new List<AircraftTrack>();
                ExpectedTracks.Add(value);
            }
        }

        public JsonStimulus(String file)
        {
            this.InputFile = file;
            SuccessStateStimulus = true;
            this.ExpectedTracks = new List<AircraftTrack>();
        }

        public JsonStimulus(String file, bool successStimulus)
        {
            this.InputFile = file;
            this.SuccessStateStimulus = successStimulus;
            this.ExpectedTracks = new List<AircraftTrack>();
        }

    }
}

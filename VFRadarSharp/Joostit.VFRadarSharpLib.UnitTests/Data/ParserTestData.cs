using JoostIT.Tracking.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Joostit.VFRadarSharpLib.UnitTests.Data
{
    public class ParserTestData
    {
        public String InputFile { get; set; }
        public List<AircraftTrack> ExpectedResults { get; set; }

        public AircraftTrack ExpectedResult
        {
            get
            {
                Assert.AreEqual<int>(1, ExpectedResults.Count, "Expected to have exactly one track in the list");
                return ExpectedResults[0];
            }
            set
            {
                this.ExpectedResults = new List<AircraftTrack>();
                ExpectedResults.Add(value);
            }
        }

        public ParserTestData()
        {
            this.InputFile = null;
            this.ExpectedResults = new List<AircraftTrack>();
        }

        public ParserTestData(String file)
        {
            this.InputFile = file;
            this.ExpectedResults = new List<AircraftTrack>();
        }

        public ParserTestData(String file, List<AircraftTrack> result)
        {
            this.InputFile = file;
            this.ExpectedResults = result;
        }

        public ParserTestData(String file, AircraftTrack singleTrack)
        {
            this.InputFile = file;
            this.ExpectedResults = new List<AircraftTrack>();
            ExpectedResults.Add(singleTrack);
        }
    }
}

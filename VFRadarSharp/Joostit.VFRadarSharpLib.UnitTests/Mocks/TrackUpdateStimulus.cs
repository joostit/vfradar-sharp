using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Mocks
{
    public class TrackUpdateStimulus
    {
        public string Description { get; set; }
        public List<AircraftTrack> Tracks { get; set; }
        public bool IsSuccess { get; set; }
    }
}

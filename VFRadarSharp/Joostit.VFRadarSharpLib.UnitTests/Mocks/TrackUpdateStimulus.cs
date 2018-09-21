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

        public AircraftTrack SingleTrack
        {
            get
            {
                if (Tracks.Count != 1)
                {
                    throw new InvalidOperationException("The SingleTrack property can only be used when there's only one track in the stimulus");
                }
                return Tracks[0];
            }
        }
    }
}

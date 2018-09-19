using Joostit.VFRadarSharpLib.UnitTests.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement
{
    public abstract class TrackUpdateScenario
    {
        public int NextStimulusIndex { get; private set; } = 0;

        private List<TrackUpdateStimulus> stimuli = new List<TrackUpdateStimulus>();

        public TrackUpdateScenario()
        {
            FillScenario();
        }

        public TrackUpdateStimulus Next()
        {
            TrackUpdateStimulus stimulus = stimuli[NextStimulusIndex];
            NextStimulusIndex++;
            return stimulus;
        }


        protected void AddStep(TrackUpdateStimulus stimulus)
        {
            stimuli.Add(stimulus);
        }

        protected abstract void FillScenario();

    }
}

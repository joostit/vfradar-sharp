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
        public int LastStimulusIndex { get; private set; } = -1;

        private List<TrackUpdateStimulus> stimuli = new List<TrackUpdateStimulus>();

        public TrackUpdateScenario()
        {
            FillScenario();
        }

        public TrackUpdateStimulus Next()
        {
            LastStimulusIndex++;
            TrackUpdateStimulus stimulus = stimuli[LastStimulusIndex];
            return stimulus;
        }

        public TrackUpdateStimulus GetLastStimulus()
        {
            return stimuli[LastStimulusIndex];
        }

        protected void AddStep(TrackUpdateStimulus stimulus)
        {
            stimuli.Add(stimulus);
        }

        protected abstract void FillScenario();

    }
}

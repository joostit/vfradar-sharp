using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.TrackManagement.Scenarios
{
    public class EmptyScenario : TrackUpdateScenario
    {
        protected override void FillScenario()
        {
            // Don't fill the snecario since it's empty
        }
    }
}

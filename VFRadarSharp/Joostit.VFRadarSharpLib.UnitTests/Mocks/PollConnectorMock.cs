using Joostit.VFRadarSharpLib.UnitTests.JsonParsing;
using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Mocks
{
    public class PollConnectorMock : IStringDataProvider
    {

        public string StringToRead { get; set; }
        public bool SuccessState { get; set; }

        public event StringDataUpdateEventHandler NewData;

        public void DoMockedPoll()
        {
            RaiseNewData();
        }

        public void LoadStimulus(JsonStimulus stimulus)
        {
            StringToRead = TestStringLoader.Load(stimulus);
            SuccessState = stimulus.SuccessStateStimulus;
        }

        private void RaiseNewData()
        {
            NewData?.Invoke(this, new StringDataUpdateEventArgs(StringToRead, SuccessState));
        }
    }
}

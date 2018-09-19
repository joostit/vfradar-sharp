using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Utils
{
    public class EventAssert<ArgsType> where ArgsType : EventArgs
    {

        public int RaiseCount { get; private set; }

        private Action<Object, ArgsType> assertRoutine;

        public EventAssert()
        {

        }

        public EventAssert(Action<Object, ArgsType> assertRoutine)
        {
            this.assertRoutine = assertRoutine;
        }

        
        public void HandleEvent(Object sender, ArgsType args)
        {
            RaiseCount++;

            assertRoutine?.Invoke(sender, args);
        }


        internal void AssertRaiseCount(int expected, String message)
        {
            Assert.AreEqual<int>(expected, RaiseCount, message);
        }
    }
}

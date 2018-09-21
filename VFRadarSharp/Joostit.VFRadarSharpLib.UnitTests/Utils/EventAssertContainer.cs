using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Utils
{
    internal class EventAssertContainer<ArgsType>
        where ArgsType : EventArgs
    {

        private Action<Object, ArgsType, String> assertRoutine;

        public String EventName { get; private set; }
        public int ExpectedRaiseCount { get; private set; }
        public int ActualRaiseCount { get; private set; } = 0;


        internal void Attach(Object source, String eventName, Action<Object, ArgsType, String> assertRoutine, int expectedRaiseCount)
        {
            this.ExpectedRaiseCount = expectedRaiseCount;
            this.EventName = eventName;
            this.assertRoutine = assertRoutine;
            var eventInfo = source.GetType().GetEvent(EventName);
            var methodInfo = this.GetType().GetMethod(nameof(Handle), BindingFlags.NonPublic | BindingFlags.Instance);

            Delegate handler = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, methodInfo);
            eventInfo.AddEventHandler(source, handler);
        }


        private void Handle(object sender, ArgsType args)
        {
            ActualRaiseCount++;
            assertRoutine?.Invoke(sender, args, EventName);
        }

        internal void AssertRaiseCount(String messagePrefix)
        {
            Assert.AreEqual<int>(ExpectedRaiseCount, ActualRaiseCount, messagePrefix + " \nEvent: '" + EventName + "'");
        }
    }
}

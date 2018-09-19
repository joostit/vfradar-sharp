using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Utils
{
    public class EventAssert<ArgsType>
        where ArgsType : EventArgs
    {
        private List<EventAssertContainer<ArgsType>> handlerContainers = new List<EventAssertContainer<ArgsType>>();

        public void Attach(Object source, String eventName, int expectedRaiseCount, Action<Object, ArgsType, String> assertRoutine)
        {
            EventAssertContainer<ArgsType> container = new EventAssertContainer<ArgsType>();
            container.Attach(source, eventName, assertRoutine, expectedRaiseCount);
            handlerContainers.Add(container);
        }

        public void Attach(Object source, String eventName, int expectedRaiseCount)
        {
            Attach(source, eventName, expectedRaiseCount, null);
        }

        public void AssertRaiseCount(String messagePrefix)
        {
            foreach (var container in handlerContainers)
            {
                container.AssertRaiseCount(messagePrefix);
            }
        }
    }
}

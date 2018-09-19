using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Utils
{
    public static class AssertUtils
    {
        public static void AssertNoThrow(string message, Action action)
        {
            try
            {
                action();
            }
            catch (AssertFailedException)
            {
                // Make sure assertion exceptions are thrown to make the unit tests work
                throw;
            }
            catch (Exception exc)
            {
                Assert.Fail(message + " \nException: " + exc.ToString());
            }
        }
    }
}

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

        public static void AssertThrow(Type exceptionType, string message, Action action)
        {
            try
            {
                action();
                Assert.Fail(message + " \nExpected " + exceptionType.Name);
            }
            catch (AssertFailedException)
            {
                // Make sure assertion exceptions are thrown to make the unit tests work
                throw;
            }
            catch (Exception expectedException) when (expectedException.GetType() == exceptionType)
            {
                // If this exception gets thrown, this is success
            }
            catch(Exception otherException)
            {
                Assert.Fail(message + " \nExpected " + exceptionType.Name + ", but got " + otherException.GetType().Name + " instead");
            }
        }


        public static void AssertHasFlag(Enum value, Enum flag, String message)
        {
            Assert.IsTrue(value.HasFlag(flag), message + " \nFlag: " + flag.ToString());
        }

        public static void AssertNotHasFlag(Enum value, Enum flag, String message)
        {
            Assert.IsFalse(value.HasFlag(flag), message + " \nFlag: " + flag.ToString());
        }
    }



}

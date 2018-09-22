using Joostit.VFRadarSharpLib.UnitTests.Utils;
using JoostIT.VFRadarSharpLib.Tracking;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Tests
{
    [TestClass]
    public class AircraftRegistrationTest
    {

        [TestMethod]
        public void DashNoDashShouldCreateEqualHash()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-798");

            Assert.AreEqual<int>(reg1.GetHashCode(), reg2.GetHashCode(), "The two registrations should return the same hash code, even though they differ in having a dash character");
        }

        [TestMethod]
        public void DifferentCharacterCaseCreateEqualHash()
        {
            AircraftRegistration reg1 = new AircraftRegistration("ph798");
            AircraftRegistration reg2 = new AircraftRegistration("PH798");

            Assert.AreEqual<int>(reg1.GetHashCode(), reg2.GetHashCode(), "The two registrations should return the same hash code, even though they differ in character casing");
        }

        [TestMethod]
        public void TestCompareWithNullShouldNotBeEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("ph798");
            AircraftRegistration reg2 = null;

            Assert.IsFalse(reg1.Equals(reg2), "A comparisson with null should return false");
        }

        [TestMethod]
        public void TestEqualsWithOtherRegistrationShouldBeEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("ph798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-798");

            Assert.IsTrue(reg1.Equals(reg2), "Equals() should return true even when the other object contains ");
        }

        [TestMethod]
        public void TestNullStringShouldThrowException()
        {
            AssertUtils.AssertThrow(typeof(InvalidOperationException), "Setting a null in the constructor should not be possible", () =>
            {
                AircraftRegistration reg = new AircraftRegistration(null);
            });
        }

        [TestMethod]
        public void TestEmptyStringShouldThrowException()
        {
            AssertUtils.AssertThrow(typeof(InvalidOperationException), "Setting an empty string in the constructor should not be possible", () =>
            {
                AircraftRegistration reg = new AircraftRegistration("");
            });
        }

        [TestMethod]
        public void TestWhitespaceStringShouldThrowException()
        {
            AssertUtils.AssertThrow(typeof(InvalidOperationException), "Setting a whitespace only string in the constructor should not be possible", () =>
            {
                AircraftRegistration reg = new AircraftRegistration(" ");
            });
        }

        [TestMethod]
        public void TestAddingAndFindingInDictionary()
        {
            Dictionary<AircraftRegistration, String> dict = new Dictionary<AircraftRegistration, string>();
            String valueToAdd = "reg1Value";
            String found = null;
            AircraftRegistration reg1 = new AircraftRegistration("PH-1ABC");

            AssertUtils.AssertNoThrow("Didn't expect an exception while adding or removing a registration", () =>
            {
                dict.Add(reg1, valueToAdd);
                found = dict["ph1abc"];
            });

            Assert.AreEqual<string>(valueToAdd, found, "Extected the values found by the keys to be equal ");
        }

        [TestMethod]
        public void TestImplicitConversionFromString()
        {
            String regString = "PHABC";

            // Do the implicit conversion here
            AircraftRegistration reg = regString;

            Assert.AreEqual<string>(regString, reg.Registration, "Expected the registration to have the given String value after implicit conversion");
        }

        [TestMethod]
        public void TestImplicitConversionToString()
        {
            String regString = "PHABC";
            AircraftRegistration reg = new AircraftRegistration(regString);

            // Do the implicit conversion here
            String converted = reg;

            Assert.AreEqual<string>(regString, converted, "Expected the registration to have the given String value after implicit conversion");
        }

        [TestMethod]
        public void TestEqualsOperatorOverloadWhenEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH-798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-798");

            Assert.IsTrue(reg1 == reg2, "Expected true when using the overloaded ==");
        }

        [TestMethod]
        public void TestEqualsOperatorOverloadWhenNotEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH-798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-123");

            Assert.IsFalse(reg1 == reg2, "Expected false when using the overloaded ==");
        }

        [TestMethod]
        public void TestNotEqualsOperatorOverloadWhenEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH-798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-798");

            Assert.IsFalse(reg1 != reg2, "Expected false when using the overloaded !=");
        }

        [TestMethod]
        public void TestNotEqualsOperatorOverloadWhenNotEqual()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH-798");
            AircraftRegistration reg2 = new AircraftRegistration("PH-123");

            Assert.IsTrue(reg1 != reg2, "Expected true when using the overloaded !=");
        }

        [TestMethod]
        public void TestEqualsOperatorOverloadWhenFirstNulll()
        {
            AircraftRegistration reg1 = null;
            AircraftRegistration reg2 = new AircraftRegistration("PH-798");

            Assert.IsFalse(reg1 == reg2, "Expected false when using the overloaded == with the first object is null");
        }

        [TestMethod]
        public void TestEqualsOperatorOverloadWhenSecondNull()
        {
            AircraftRegistration reg1 = new AircraftRegistration("PH-798");
            AircraftRegistration reg2 = null;

            Assert.IsFalse(reg1 == reg2, "Expected false when using the overloaded == with the second object is null");
        }

        [TestMethod]
        public void TestEqualsOperatorOverloadWhenBothNull()
        {
            AircraftRegistration reg1 = null;
            AircraftRegistration reg2 = null;

            Assert.IsTrue(reg1 == reg2, "Expected true when using the overloaded == with both objects null");
        }

    }
}

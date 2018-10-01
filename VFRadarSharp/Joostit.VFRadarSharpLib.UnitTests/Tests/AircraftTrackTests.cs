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
    public class AircraftTrackTests
    {
        [TestMethod]
        public void TestHasRegistration()
        {
            AircraftTrack track = new AircraftTrack()
            {
                TrackId = 1,
            };

            Assert.IsFalse(track.HasRegistration, "There should be no registration");

            track.Registration = "PH-ABC";

            Assert.IsTrue(track.HasRegistration, "HasRegistration should be true");
        }


        [TestMethod]
        public void TestCloneContentsAreEqual()
        {
            AircraftTrack track = new AircraftTrack()
            {
                TrackId = 1,
                Registration = "PH-ABC",
                State = AirborneStates.Ground,
            };

            AircraftTrack clone = track.CreateClone();

            Assert.AreEqual<int>(track.TrackId, clone.TrackId, "Expected the TrackID to be cloned");
            Assert.AreEqual<string>(track.Registration, clone.Registration, "Expected the Registration to be cloned");
            Assert.AreEqual<AirborneStates>(track.State, clone.State, "Expected the AirborneState to be cloned");
        }

        [TestMethod]
        public void TestCloneNotSameReference()
        {
            AircraftTrack track = new AircraftTrack()
            {
                TrackId = 1,
            };

            AircraftTrack clone = track.CreateClone();

            Assert.IsFalse(Object.ReferenceEquals(track, clone), "The original track and its clone shouldn't have the same reference");
        }

        [TestMethod]
        public void TestClonePropertiesNotSameReference()
        {
            AircraftTrack track = new AircraftTrack()
            {
                TrackId = 1,
                Registration = "PH-REG",
                State = AirborneStates.Airborne,
            };

            AircraftTrack clone = track.CreateClone();

            Assert.IsFalse(Object.ReferenceEquals(track.Registration, clone.Registration), "The original track Registration property and its clone's registration property shouldn't have the same reference");
        }

        [TestMethod]
        public void TestEqualsString()
        {
            AircraftTrack track = new AircraftTrack()
            {
                TrackId = 1,
                Registration = "PH-REG1",
                State = AirborneStates.Airborne,
            };

            Assert.IsTrue(track.Registration.Equals("PH-REG1"), "The Equals(String) method is expected to return True when provided with an equal string.");
            Assert.IsTrue(track.Registration.Equals("PH-reg1"), "The Equals(String) method is expected to return True when provided with a registration of equal value");
            Assert.IsTrue(track.Registration.Equals("PHREG1"), "The Equals(String) method is expected to return True when provided with a registration of equal value");
            Assert.IsFalse(track.Registration.Equals("PH-ABC1"), "The equals(String) method is expected to return false when the registrations are not equal");
        }

    }
}

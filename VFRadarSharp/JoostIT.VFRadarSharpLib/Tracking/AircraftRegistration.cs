using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Implements an equatable registration code where character case and the Dash are not taken into account
    /// </summary>
    public class AircraftRegistration : IEquatable<AircraftRegistration>
    {
        /// <summary>
        /// Gets the Registration value
        /// </summary>
        public string Registration { get; private set; }

        private int hashCode;

        /// <summary>
        /// Creates a new registration object
        /// </summary>
        /// <param name="registration"></param>
        public AircraftRegistration(String registration)
        {
            if (String.IsNullOrWhiteSpace(registration))
            {
                throw new InvalidOperationException("Cannot create a Registration object from null or an empty string");
            }

            Registration = registration;
            String equatableString = registration.Trim().Replace("-", "").ToUpper();
            hashCode = equatableString.GetHashCode();
        }


        /// <summary>
        /// Returns the equatable hashcode for this registration 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return hashCode;
        }


        /// <summary>
        /// Returns true if this registration equals the other
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(AircraftRegistration other)
        {
            if (other == null) { return false; }

            return (this.hashCode == other.GetHashCode());
        }


        /// <summary>
        /// returns true if this registration equals the other objects value
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj == null) { return false; }

            return (this.GetHashCode() == obj.GetHashCode());
        }

        /// <summary>
        /// Implicitly converts the registration to a String
        /// </summary>
        /// <param name="registration"></param>
        public static implicit operator string(AircraftRegistration registration)
        {
            return registration.Registration;
        }

        /// <summary>
        /// Implicitly converts a string to a registration
        /// </summary>
        /// <param name="registration"></param>
        public static implicit operator AircraftRegistration(string registration)
        {
            return new AircraftRegistration(registration);
        }


        /// <summary>
        /// Returns a string representation of this object
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (Registration != null)
            {
                return Registration;
            }
            else
            {
                return base.ToString();
            }
        }
    }
}

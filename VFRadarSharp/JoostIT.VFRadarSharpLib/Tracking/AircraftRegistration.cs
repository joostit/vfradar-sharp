using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Implements an equatable registration code where character case and the Dash are not taken into account
    /// </summary>
    public class AircraftRegistration : IEquatable<AircraftRegistration>, ICloneable
    {
        private string _registration = null;
        private int hashCode;


        /// <summary>
        /// Gets the Registration value.
        /// </summary>
        [XmlText]
        public string Registration
        {
            get
            {
                return _registration;
            }
            set
            {
                if(value != _registration)
                {
                    if (String.IsNullOrWhiteSpace(value))
                    {
                        throw new InvalidOperationException("Cannot set the Registration to null or an empty string");
                    }

                    _registration = value;
                    this.hashCode = calculateHashCode(Registration);
                }
            }
        }

       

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
        }


        /// <summary>
        /// Creates a new registration object with no value. 
        /// This constructor should never be used without setting the Registration Property directly
        /// and is only available for deserialization purposes.
        /// </summary>
        [Obsolete("This constructor overload should never be used directly from code")]
        public AircraftRegistration()
        {
        }


        private int calculateHashCode(String input)
        {
            String equatableString = input.Trim().Replace("-", "").ToUpper();
            return equatableString.GetHashCode();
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
        /// Returns true if this registration equals the provided String
        /// </summary>
        /// <param name="otherRegistration"></param>
        /// <returns></returns>
        public bool Equals(String otherRegistration)
        {
            if (otherRegistration == null) { return false; }

            return (this.hashCode == calculateHashCode(otherRegistration));
        }


        /// <summary>
        /// returns true if this registration equals the other objects value
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as AircraftRegistration);
        }

        /// <summary>
        /// Implicitly converts the registration to a String
        /// </summary>
        /// <param name="registration"></param>
        public static implicit operator string(AircraftRegistration registration)
        {
            if (registration == null)
            {
                return null;
            }
            else
            {
                return registration.Registration;
            }
        }

        /// <summary>
        /// Implicitly converts a string to a registration
        /// </summary>
        /// <param name="registration"></param>
        public static implicit operator AircraftRegistration(string registration)
        {
            if (registration == null)
            {
                return null;
            }
            else
            {
                return new AircraftRegistration(registration);
            }
        }


        /// <summary>
        /// Returns if two AircraftRegistration object represent the same value
        /// </summary>
        /// <param name="reg1"></param>
        /// <param name="reg2"></param>
        /// <returns></returns>
        public static bool operator ==(AircraftRegistration reg1, AircraftRegistration reg2)
        {
            if(Object.ReferenceEquals(reg1, reg2))
            {
                return true;
            }

            if(Object.ReferenceEquals(reg1, null))
            {
                return false;
            }

            return reg1.Equals(reg2);
        }

        /// <summary>
        /// Returns if two AircraftRegistration object do not represent the same value
        /// </summary>
        /// <param name="reg1"></param>
        /// <param name="reg2"></param>
        /// <returns></returns>
        public static bool operator !=(AircraftRegistration reg1, AircraftRegistration reg2)
        {
            return !(reg1 == reg2);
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

        /// <summary>
        /// Creates a deep clone of this object
        /// </summary>
        /// <returns></returns>
        public AircraftRegistration CreateClone()
        {
            return new AircraftRegistration(Registration);
        }

        /// <summary>
        /// Creates a deep clone of this object
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            return CreateClone();
        }
    }
}

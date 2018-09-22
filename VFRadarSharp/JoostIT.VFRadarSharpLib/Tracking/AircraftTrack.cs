using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    /// <summary>
    /// Represents a tracked aircraft (called a 'track')
    /// </summary>
    [XmlRoot]
    public class AircraftTrack: ICloneable
    {

        /// <summary>
        /// Defines an invalid (or no) TrackID
        /// </summary>
        public const int NO_TRACKID = int.MinValue;

        /// <summary>
        /// Gets or sets the unique trackID for this track, assigned by VFRadar-Core
        /// </summary>
        [XmlAttribute]
        public int TrackId { get; set; } = NO_TRACKID;

        /// <summary>
        /// Gets or sets the registration for this aircraft
        /// </summary>
        [XmlElement]
        public AircraftRegistration Registration { get; set; }

        /// <summary>
        /// Gets if this aircraft has a Registration set
        /// </summary>
        [XmlIgnore]
        public Boolean HasRegistration
        {
            get
            {
                return !(Registration == null);
            }
        }

        /// <summary>
        /// Gets or sets the tracked aircraft's state
        /// </summary>
        [XmlElement]
        public AirborneStates State { get; set; } = AirborneStates.Unknown;


        internal TrackProperties Update(AircraftTrack update)
        {
            TrackProperties changedProperties = TrackProperties.None;

            if (TrackId != update.TrackId)
            {
                TrackId = update.TrackId;
                changedProperties |= TrackProperties.TrackId;
            }

            if (Registration != update.Registration)
            {
                Registration = update.Registration;
                changedProperties |= TrackProperties.Registration;
            }

            if (State != update.State)
            {
                State = update.State;
                changedProperties |= TrackProperties.State;
            }


            return changedProperties;
        }

        /// <summary>
        /// Gets flags for each property this track has
        /// </summary>
        /// <returns></returns>
        public TrackProperties GetProperties()
        {
            TrackProperties properties = TrackProperties.None;

            if (TrackId != NO_TRACKID) { properties |= TrackProperties.TrackId; }
            if (State != AirborneStates.Unknown) { properties |= TrackProperties.State; }
            if (HasRegistration) { properties |= TrackProperties.Registration; }

            return properties;
        }

        /// <summary>
        /// Returns a String representation of this object
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if(TrackId == NO_TRACKID)
            {
                return this.GetType().Name;
            }
            else
            {
                return this.GetType().Name + "_#" + TrackId;
            }
            
        }

        /// <summary>
        /// Creates a deep cloned object
        /// </summary>
        /// <returns>The cloned new aircraftTrack as an Object</returns>
        public object Clone()
        {
            return CreateClone();
        }

        /// <summary>
        /// Creates a deep cloned AircraftTrack object
        /// </summary>
        /// <returns>The cloned new AircraftTrack</returns>
        public AircraftTrack CreateClone()
        {
            AircraftTrack newObject = new AircraftTrack()
            {
                TrackId = this.TrackId,
                State = this.State,
            };

            if(this.Registration != null)
            {
                newObject.Registration = this.Registration.CreateClone();
            }

            return newObject;
        }

    }
}

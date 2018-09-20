using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Tracking
{
    public class AircraftTrack
    {
        public const int NO_TRACKID = int.MinValue;

        public int TrackId { get; set; } = NO_TRACKID;

        public String Registration { get; set; }

        public Boolean HasRegistration
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Registration);
            }
        }

        public AirborneStates State { get; set; } = AirborneStates.Unknown;


        internal TrackProperties Update(AircraftTrack update)
        {
            TrackProperties changedProperties = TrackProperties.None;

            if(TrackId != update.TrackId)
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


        public TrackProperties GetProperties()
        {
            TrackProperties properties = TrackProperties.None;

            if (TrackId != NO_TRACKID) { properties |= TrackProperties.TrackId; }
            if (State != AirborneStates.Unknown) { properties |= TrackProperties.State; }
            if (HasRegistration) { properties |= TrackProperties.Registration; }

            return properties;
        }


        public string ToFriendlyString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("#" + TrackId + " ");
            if (HasRegistration)
            {
                sb.Append(Registration + "  ");
            }
            else
            {
                sb.Append("       ");
            }

            sb.Append(State.ToString());
            return sb.ToString();
        }

        public override string ToString()
        {
            return this.GetType().Name + "_#" + TrackId;
        }
    }
}

using JoostIT.VFRadarSharpLib.JsonParsing;
using JoostIT.VFRadarSharpLib.Tracking;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Joostit.VFRadarSharpLib.CoreSimulator
{
    [XmlRoot]
    public class TracksList : XmlSettingsBase<TracksList>
    {

        private String description = "\n" +
            " Format per track: \n" +
            " <AircraftTrack TrackId={int}>\n" +
            "    <Registration>{String}</Registration>\n" +
            "    <State>{AirborneStates}</State>\n" +
            " </AircraftTrack>\n" +
            "\n" +
            " TrackId attribute     ->  Mandatory unique int \n" +
            " Registration element  ->  Optional String (should be unique) \n" +
            " State element         ->  Optional enum (Unknown | Ground | Airborne)\n" +
            "\n";


        public TracksList()
        {
            base.XmlDescription = description;
        }

        [XmlArray]
        public List<AircraftTrack> Tracks { get; set; } = new List<AircraftTrack>();


        public string GetAsJson()
        {
            JArray jsonData = new JArray();

            foreach (var track in Tracks)
            {
                jsonData.Add(createJsonObject(track));
            }

            return jsonData.ToString();
        }

        private JObject createJsonObject(AircraftTrack track)
        {
            JObject jsonTrack = new JObject();

            jsonTrack[JsonKeys.TrackId] = track.TrackId;
            if (track.HasRegistration)
            {
                jsonTrack[JsonKeys.Registration] = track.Registration.Registration;
            }
            jsonTrack[JsonKeys.AirborneState] = track.State.ToString();

            return jsonTrack;
        }
    }
}

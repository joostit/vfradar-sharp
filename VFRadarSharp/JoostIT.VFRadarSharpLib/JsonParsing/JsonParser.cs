using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JoostIT.VFRadarSharpLib.Tracking;
using JoostIT.VFRadarSharpLib.Interfaces;

namespace JoostIT.VFRadarSharpLib.JsonParsing
{

    /// <summary>
    /// Utility which parses JSON Strings into a Track List update
    /// </summary>
    public class JsonParser : ITrackUpdateProvider
    {
        /// <summary>
        /// Gets raised when there's a new track update available
        /// </summary>
        public event TrackUpdateEventHandler NewUpdate;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dataProvider">The data source providing the JSON strings</param>
        public JsonParser(IStringDataProvider dataProvider)
        {
            dataProvider.NewData += DataProvider_NewData;
        }

        private void DataProvider_NewData(object sender, StringDataUpdateEventArgs args)
        {
            String jsonString = args.Data;
            if (args.IsSuccessful && args.Data != null)
            {
                List<AircraftTrack> tracks = ParseJsonToTrackList(jsonString);
                RaiseNewUpdateEvent(tracks);
            }
            else
            {
                RaiseUnsuccessfulNewUpdateEvent();
            }
        }


        private List<AircraftTrack> ParseJsonToTrackList(String jsonString)
        {
            List<AircraftTrack> tracks = new List<AircraftTrack>();

            try
            {
                JArray jsonArray = JArray.Parse(jsonString);
                foreach (JToken trackToken in jsonArray)
                {
                    AircraftTrack track = ParseSingleTrackObject(trackToken);
                    if (track != null)
                    {
                        tracks.Add(track);
                    }
                }
            }
            catch (JsonReaderException)
            {
                tracks = null;
            }

            return tracks;
        }


        private AircraftTrack ParseSingleTrackObject(JToken trackToken)
        {
            AircraftTrack track = new AircraftTrack();

            JToken trackIdToken = trackToken[JsonKeys.TrackId];
            if (trackIdToken != null)
            {
                track.TrackId = trackIdToken.Value<int>();
            }
            else
            {
                return null;
            }

            JToken regToken = trackToken[JsonKeys.Registration];
            if (regToken != null)
            {
                track.Registration = regToken.Value<String>();
            }

            JToken stateToken = trackToken[JsonKeys.AirborneState];
            if (stateToken != null)
            {
                String stateString = stateToken.Value<string>();

                AirborneStates state = AirborneStates.Unknown;
                Enum.TryParse<AirborneStates>(stateString, out state);
                track.State = state;
            }

            return track;
        }

        private void RaiseNewUpdateEvent(List<AircraftTrack> tracks)
        {
            NewUpdate?.Invoke(this, new TrackUpdateEventArgs(tracks));
        }

        private void RaiseUnsuccessfulNewUpdateEvent()
        {
            NewUpdate?.Invoke(this, new TrackUpdateEventArgs(null));
        }

    }
}

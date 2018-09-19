using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JoostIT.Tracking.VFRadarSharpLib;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace JoostIT.VFRadarSharpLib.Connection
{
    public class JsonDataParser : IDataParser, ITrackUpdateProvider
    {

        private readonly IPollConnector reader;

        public event TrackUpdateEventHandler NewUpdate;

        public JsonDataParser(IPollConnector reader)
        {
            this.reader = reader;
        }

        public List<AircraftTrack> Read(bool raiseNewUpdateEvent = true)
        {
            String jsonString = GetJsonStringFromReader();
            List<AircraftTrack> tracks = ParseJsonToTrackList(jsonString);

            if (raiseNewUpdateEvent)
            {
                RaiseNewUpdateEvent(tracks);
            }

            return tracks;
        }


        private string GetJsonStringFromReader()
        {
            return reader.Read();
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
            catch (JsonReaderException ex)
            {
                // ToDo: Process exception here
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
                track.State = (AirborneStates)Enum.Parse(typeof(AirborneStates), stateString);
            }

            return track;
        }


        private void RaiseNewUpdateEvent(List<AircraftTrack> newTracks)
        {
            NewUpdate?.Invoke(this, new TrackUpdateEventArgs(newTracks));
        }

    }
}

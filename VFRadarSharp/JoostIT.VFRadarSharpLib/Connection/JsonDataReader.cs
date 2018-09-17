using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JoostIT.Tracking.VFRadarSharpLib;

namespace JoostIT.VFRadarSharpLib.Connection
{
    public class JsonDataReader : IDataParser
    {
        private Timer updateTimer;
        private readonly IPollConnector reader;
        private readonly int updateIntervalMs = 1000;

        public JsonDataReader(IPollConnector reader)
        {
            this.reader = reader;
        }


        public void StartReading()
        {
            updateTimer = new Timer(UpdateTimerTicker, null, updateIntervalMs, updateIntervalMs);
        }


        private void UpdateTimerTicker(Object _)
        {

        }


        public void Stop()
        {
            updateTimer.Change(Timeout.Infinite, Timeout.Infinite);
            updateTimer.Dispose();
        }


        public List<AircraftTrack> DoSingleRead()
        {
            String jsonString = GetJsonStringFromReader();
            List<AircraftTrack> tracks = ParseJsonToTrackList(jsonString);
            return tracks;
        }


        private string GetJsonStringFromReader()
        {
            return reader.Read();
        }

        private List<AircraftTrack> ParseJsonToTrackList(String jsonString)
        {
            List<AircraftTrack> tracks = new List<AircraftTrack>();

            // ToDo: Implement

            return tracks;
        }

    }
}

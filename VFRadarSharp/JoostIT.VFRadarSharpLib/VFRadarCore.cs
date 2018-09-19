using JoostIT.VFRadarSharpLib.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class VFRadarCore : IVFRadarCore
    {
        private Timer updateTimer;
        private TrackManager trackManager;
        private JsonDataParser connection;

        public int UpdateIntervalMs
        {
            get;
            private set;
        }
        
        public string Url
        {
            get;
            private set;
        }


        public ITrackList Tracks
        {
            get
            {
                return trackManager;
            }
        }


        public VFRadarCore(String url, int updateIntervalMs)
        {
            this.Url = url;
            this.UpdateIntervalMs = updateIntervalMs;
            initializeReader();
        }


        private void initializeReader()
        {
            HttpPollConnector reader = new HttpPollConnector(Url);
            connection = new JsonDataParser(reader);
        }

        private void UpdateTimerTicker(Object _)
        {

        }


        public void Stop()
        {
            updateTimer.Change(Timeout.Infinite, Timeout.Infinite);
            updateTimer.Dispose();
        }

        public void Start()
        {
            updateTimer = new Timer(UpdateTimerTicker, null, UpdateIntervalMs, UpdateIntervalMs);
        }


    }
}

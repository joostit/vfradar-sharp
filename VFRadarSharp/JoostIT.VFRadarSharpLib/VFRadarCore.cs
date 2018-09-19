using JoostIT.VFRadarSharpLib.HttpConnector;
using JoostIT.VFRadarSharpLib.JsonParsing;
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
        private JsonParser jsonParser;
        private HttpPollConnector httpReader;
        private bool isReading = false;

        public event ErrorEventHandler ErrorOccured;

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
            Initialize();
        }


        private void Initialize()
        {
            httpReader = new HttpPollConnector(Url);
            jsonParser = new JsonParser(httpReader);
            trackManager = new TrackManager(jsonParser);
        }

        private void UpdateTimerTicker(Object _)
        {
            if (!isReading)
            {
                isReading = true;
                try
                {
                    httpReader.Poll();
                }
                catch (Exception exc)
                {
                    RaiseErrorOccured(exc);
                }
                finally
                {
                    isReading = false;
                }
            }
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


        private void RaiseErrorOccured(Exception exc)
        {
            ErrorOccured?.Invoke(this, new ErrorEventArgs(exc));
        }

    }
}

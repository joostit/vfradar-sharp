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
    public class VFRadarCore : IVFRadarCore, IDisposable
    {
        public const int INVALID_INTERVAL = -1;
        private Boolean disposed = false;
        private Timer updateTimer;
        private TrackManager trackManager;
        private JsonParser jsonParser;
        private HttpPollConnector httpReader;
        private volatile bool isReading = false;
        private volatile bool hasStarted = false;

        public event ErrorEventHandler ErrorOccured;

        private int? _updateIntervalMs;
        public int UpdateIntervalMs
        {
            get
            {
                if(_updateIntervalMs == null)
                {
                    return INVALID_INTERVAL;
                }
                else
                {
                    return _updateIntervalMs.Value;
                }
            }
            set
            {
                if (!hasStarted)
                {
                    _updateIntervalMs = value;
                }
                else
                {
                    throw new InvalidOperationException("The update interval cannot be changed while running");
                }
            }
        }

        private string _url;
        public string Url
        {
            get
            {
                return _url;
            }
            set
            {
                if (!hasStarted)
                {
                    _url = value;
                    if (httpReader != null)
                    {
                        httpReader.Url = value;
                    }
                }
                else
                {
                    throw new InvalidOperationException("The URL cannot be changed while running");
                }
            }

        }


        public ITrackList Tracks
        {
            get
            {
                return trackManager;
            }
        }


        public VFRadarCore()
        {
            Initialize();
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
            if (hasStarted)
            {
                updateTimer.Change(Timeout.Infinite, Timeout.Infinite);
                hasStarted = false;
            }
        }

        public void Start()
        {
            if (disposed) { throw new ObjectDisposedException("VFRadarCore"); }
            if (hasStarted) { throw new InvalidOperationException("The VFRadarCore system cannot be started twice"); }
            if (!ParametersValid()) { throw new InvalidOperationException("Invalid values for the UpdateInterval or URL properties"); }

            hasStarted = true;
            updateTimer = new Timer(UpdateTimerTicker, null, UpdateIntervalMs, UpdateIntervalMs);
        }

        private bool ParametersValid()
        {
            return ((UpdateIntervalMs != INVALID_INTERVAL)
                && (Url != null));
        }

        private void Initialize()
        {
            httpReader = new HttpPollConnector()
            {
                Url = this.Url,
            };
            jsonParser = new JsonParser(httpReader);
            trackManager = new TrackManager(jsonParser);
        }



        private void RaiseErrorOccured(Exception exc)
        {
            ErrorOccured?.Invoke(this, new ErrorEventArgs(exc));
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Stop();
                    updateTimer.Dispose();
                    httpReader.Dispose();
                    trackManager.Dispose();
                }
            }
            //dispose unmanaged resources
            disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        
    }
}

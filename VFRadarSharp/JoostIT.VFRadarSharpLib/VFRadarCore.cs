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
    /// <summary>
    /// Implements the connection to VFRadar-Core over JSON/http
    /// </summary>
    public class VFRadarCore : IVFRadarCore, IDisposable
    {
        /// <summary>
        /// Defines an invalid update interval
        /// </summary>
        public const int INVALID_INTERVAL = -1;

        private Boolean disposed = false;
        private Timer updateTimer;
        private TrackManager trackManager;
        private JsonParser jsonParser;
        private HttpPollConnector httpReader;
        private volatile bool isReading = false;
        private volatile bool hasStarted = false;

        private int? _updateIntervalMs;
        private string _url;

        /// <summary>
        /// Gets raised when an error occures
        /// </summary>
        public event ErrorEventHandler ErrorOccured;

        /// <summary>
        /// Gets or sets the update interval is milliseconds. Must be set before calling the Start() method
        /// </summary>
        public int UpdateIntervalMs
        {
            get
            {
                if (_updateIntervalMs == null)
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

        /// <summary>
        /// Gets or sets the VFRadar-Core URL. Must be set before calling the Start() method
        /// </summary>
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

        /// <summary>
        /// Gets the list of tracked aircraft
        /// </summary>
        public ITrackList Tracks
        {
            get
            {
                return trackManager;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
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

        /// <summary>
        /// Stops updating from VFRadar-Core
        /// </summary>
        public void Stop()
        {
            if (hasStarted)
            {
                updateTimer.Change(Timeout.Infinite, Timeout.Infinite);
                hasStarted = false;
            }
        }

        /// <summary>
        /// Starts getting updates from VFRadar-Core. The 'UpdateIntervalMs' and 'Url' properties hould be set before calling this method.
        /// </summary>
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

        /// <summary>
        /// Disposes all resources
        /// </summary>
        /// <param name="disposing"></param>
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

        /// <summary>
        /// Disposes all resources
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

    }
}

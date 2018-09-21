using JoostIT.VFRadarSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.HttpConnector
{
    public class HttpPollConnector : IStringDataProvider, IDisposable
    {
        private bool disposed = false;
        private Object downloadLock = new Object();
        private readonly WebClient webClient = new WebClient();
        public String Url { get; set; }
        private volatile bool isDownloading = false;

        public HttpPollConnector()
        {
        }

        public event StringDataUpdateEventHandler NewData;

        public void Poll()
        {
            if (disposed)
            {
                throw new ObjectDisposedException("HttpPollConnector");
            }

            if (!isDownloading)
            {
                isDownloading = true;
                try
                {
                    string readData = null;

                    lock (downloadLock)
                    {
                        try
                        {
                            readData = webClient.DownloadString(Url);
                        }
                        catch (WebException) { }
                    }

                    RaiseNewData(readData);
                }
                finally
                {
                    isDownloading = false;
                }
            }
        }


        public void RaiseNewData(String data)
        {
            NewData?.Invoke(this, new StringDataUpdateEventArgs(data));
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    webClient.Dispose();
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

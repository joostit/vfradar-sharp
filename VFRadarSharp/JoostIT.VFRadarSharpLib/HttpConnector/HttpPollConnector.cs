using JoostIT.VFRadarSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.HttpConnector
{
    public class HttpPollConnector : IStringDataProvider
    {

        private Object downloadLock = new Object();
        private readonly WebClient webClient = new WebClient();
        private readonly String url;
        private volatile bool isDownloading = false;

        public HttpPollConnector(String url)
        {
            this.url = url;
        }

        public event StringDataUpdateEventHandler NewData;

        public void Poll()
        {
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
                            readData = webClient.DownloadString(url);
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

        public string Read()
        {
            string readData = webClient.DownloadString(url);
            return readData;
        }


        public void RaiseNewData(String data)
        {
            NewData?.Invoke(this, new StringDataUpdateEventArgs(data));
        }
    }
}

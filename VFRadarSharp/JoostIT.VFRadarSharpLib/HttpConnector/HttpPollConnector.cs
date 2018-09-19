using JoostIT.VFRadarSharpLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.HttpConnector
{
    public class HttpPollConnector : IStringDataProvider
    {

        private readonly System.Net.WebClient webClient = new System.Net.WebClient();
        private readonly String url;

        public HttpPollConnector(String url)
        {
            this.url = url;
        }


        public string Read()
        {
            string readData = webClient.DownloadString(url);
            return readData;
        }
    }
}

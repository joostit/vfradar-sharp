using JoostIT.VFRadarSharpLib.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class VFRadarCore : IVFRadarCore
    {

        private TrackManager trackManager;
        private JsonDataReader connection;

        public ITrackList Tracks
        {
            get
            {
                return trackManager;
            }
        }



        public VFRadarCore(String url)
        {
            HttpPollConnector reader = new HttpPollConnector(url);
            connection = new JsonDataReader(reader);
            // ToDo: Hook up events (errors, data, connection state, etc)
        }


        public void Start()
        {

        }





    }
}

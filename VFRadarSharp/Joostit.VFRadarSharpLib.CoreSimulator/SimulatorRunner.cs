using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.CoreSimulator
{
    public class SimulatorRunner
    {
        public const int DataReloadIntervalMs = 500;
        private System.Threading.Timer dataReloadTimer;
        private WebServer server;
        private SimDataLoader dataLoader;

        public event ServerStatusEventHandler NewStatus;

        public void Start(int serverport, string dataFilePath)
        {
            try
            {
                dataLoader = new SimDataLoader();
                dataLoader.Initialize(dataFilePath);
                dataReloadTimer = new System.Threading.Timer(dataReloadHandler, null, DataReloadIntervalMs, DataReloadIntervalMs);


                string prefix = String.Format("http://localhost:{0}/", serverport);
                server = new WebServer(webServerCallback, prefix);
                server.Run();
            }
            catch (Exception exc)
            {
                raiseNewStatus(false, "Cannot start the simulator server: " + exc.Message);
            }
        }


        public void Stop()
        {
            dataReloadTimer.Dispose();

            if (server != null)
            {
                server.Stop();
            }
        }

        private void dataReloadHandler(object _)
        {
            try
            {
                dataLoader.LoadTracksListFromFile();
                raiseNewStatus(true, "");
            }
            catch (Exception exc)
            {
                raiseNewStatus(false, exc.Message);
            }
        }


        private string webServerCallback(HttpListenerRequest request)
        {
            if (dataLoader == null)
            {
                return string.Format("<HTML><BODY>No valid tracksList data available</BODY></HTML>");
            }
            else
            {
                return dataLoader.Tracks.GetAsJson();
            }
        }

        private void raiseNewStatus(bool success, String message)
        {
            NewStatus?.Invoke(this, new ServerStatusEventArgs(success, message));
        }

    }
}

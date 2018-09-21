using JoostIT.VFRadarSharpLib;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.SystemTester
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 1)
            {
                throw new ArgumentException("Expecting the VFRadar-Core URL as parameter");
            }

            String urlArgument = args[0];

            // initialize VFRadarCore connector
            VFRadarCore vfRadar = new VFRadarCore()
            {
                UpdateIntervalMs = 1000,
                Url = urlArgument
            };

            // Hook up events
            vfRadar.Tracks.TrackAdded += (s, e) => Console.WriteLine("Track Added  : " + printTrackInfo(e));
            vfRadar.Tracks.TrackRemoved += (s, e) => Console.WriteLine("Track removed: " + printTrackInfo(e));
            vfRadar.Tracks.TrackUpdated += (s, e) => Console.WriteLine("Track updated: " + printTrackInfo(e));
            vfRadar.Tracks.UpdateSuccessChanged += (s, e) => Console.WriteLine("*** Connection State Changed: " + e.IsSuccess.ToString());
            vfRadar.ErrorOccured += (s, e) => Console.WriteLine("*** ERROR OCCURED: " + e.Exception.ToString());

            // Start listening for updates
            vfRadar.Start();

            // Wait for key press
            Console.ReadKey();

            vfRadar.Stop();
            vfRadar.Dispose();
        }
        




        private static string printTrackInfo(TrackEventArgs e)
        {
            StringBuilder line = new StringBuilder();

            line.Append(fixWidth("#" + e.Track.TrackId + " ", 9));

            if (e.Track.HasRegistration)
            {
                line.Append(fixWidth(e.Track.Registration + "  ", 10));
            }
            else
            {
                line.Append(fixWidth("", 10));
            }

            line.Append(fixWidth(e.Track.State.ToString(), 12));

            if (e.Properties != TrackProperties.None)
            {
                line.Append("Updated properties: ");

                List<string> changedProperties = getSetFlags(e.Properties);
                foreach (var prop in changedProperties)
                {
                    line.Append(" ");
                    line.Append(prop);
                }
            }

            return line.ToString();
        }


        private static List<string> getSetFlags(TrackProperties properties)
        {
            List<string> result = new List<string>();

            foreach (TrackProperties r in Enum.GetValues(typeof(TrackProperties)))
            {

                if ((properties & r) == r)
                {
                    if ((r != TrackProperties.None) && (r != TrackProperties.All))
                    {
                        result.Add(r.ToString());
                    }
                }
            }

            return result;
        }


        private static string fixWidth(string txt, int size)
        {
            String retVal = txt;
            int toAdd = size - txt.Length;

            if(toAdd > 0)
            {
                retVal += new string(' ', toAdd);
            }
            return retVal;
        }

        
    }
}

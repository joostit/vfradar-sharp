using JoostIT.VFRadarSharpLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpSystemTester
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
            vfRadar.Tracks.TrackAdded += (s, e) => Console.WriteLine("Track Added  : " + e.Track.ToFriendlyString());
            vfRadar.Tracks.TrackRemoved += (s, e) => Console.WriteLine("Track removed: " + e.Track.ToFriendlyString());
            vfRadar.Tracks.TrackUpdated += (s, e) => Console.WriteLine("Track updated: " + e.Track.ToFriendlyString());
            vfRadar.Tracks.UpdateSuccessChanged += (s, e) => Console.WriteLine("*** Connection State Changed: " + e.IsSuccess.ToString());
            vfRadar.ErrorOccured += (s, e) => Console.WriteLine("*** ERROR OCCURED: " + e.Exception.ToString());

            // Start listening for updates
            vfRadar.Start();

            // Wait for key press
            Console.ReadKey();

            vfRadar.Stop();
        }
        
    }
}

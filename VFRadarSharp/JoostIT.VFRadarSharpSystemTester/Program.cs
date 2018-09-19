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

            String url = args[0];

            VFRadarCore vfRadar = new VFRadarCore(url, 1000);
            vfRadar.Tracks.TrackAdded += Tracks_TrackAdded;
            vfRadar.Tracks.TrackRemoved += Tracks_TrackRemoved;
            vfRadar.Tracks.TrackUpdated += Tracks_TrackUpdated;
            vfRadar.Tracks.UpdateSuccessChanged += Tracks_UpdateSuccessChanged;
            vfRadar.ErrorOccured += VfRadar_ErrorOccured;

            vfRadar.Start();

            Console.ReadKey();

        }

        private static void VfRadar_ErrorOccured(object sender, ErrorEventArgs args)
        {
            Console.WriteLine("*** ERROR OCCURED: " + args.Exception.ToString());
        }

        private static void Tracks_UpdateSuccessChanged(object sender, VFRadarSharpLib.Tracking.UpdateStateEventArgs args)
        {
            Console.WriteLine("*** UpdateSuccess State Changed: " + args.IsSuccess.ToString());
        }

        private static void Tracks_TrackUpdated(object sender, VFRadarSharpLib.Tracking.TrackEventArgs args)
        {
            Console.WriteLine("Track updated: " + args.Track.ToFriendlyString());
        }

        private static void Tracks_TrackRemoved(object sender, VFRadarSharpLib.Tracking.TrackEventArgs args)
        {
            Console.WriteLine("Track removed: " + args.Track.ToFriendlyString());
        }

        private static void Tracks_TrackAdded(object sender, VFRadarSharpLib.Tracking.TrackEventArgs args)
        {
            Console.WriteLine("Track Added  : " + args.Track.ToFriendlyString());
        }
    }
}

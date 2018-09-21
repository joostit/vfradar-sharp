using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.CoreSimulator
{
    public class SimDataLoader
    {
        private String dataFilePath = "dataFilePath";
        
        public TracksList Tracks { get; private set; } = new TracksList();

        internal void Initialize(String dataFilePath)
        {
            this.dataFilePath = dataFilePath;
            validateDataFile(dataFilePath);
        }


        public void LoadTracksListFromFile()
        {
            Tracks = TracksList.Load(dataFilePath);
        }

        
        private void validateDataFile(string dataFilePath)
        {
            if (!File.Exists(dataFilePath))
            {
                TracksList newList = FillTracksListWithSimulatedData();
         
                newList.SaveToFile(dataFilePath);
            }
        }

        private TracksList FillTracksListWithSimulatedData()
        {
            TracksList tracks = new TracksList();

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 0,
                Registration = "PH-798",
                State = AirborneStates.Ground,
            });

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 2,
                Registration = "PH-764",
                State = AirborneStates.Unknown,
            });

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 5,
                Registration = "PH-712",
                State = AirborneStates.Airborne,
            });

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 9,
                Registration = "PH-1480",

            });

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 10,
            });

            tracks.Tracks.Add(new AircraftTrack()
            {
                TrackId = 11,
                State = AirborneStates.Airborne,
            });


            return tracks;
        }
    }
}

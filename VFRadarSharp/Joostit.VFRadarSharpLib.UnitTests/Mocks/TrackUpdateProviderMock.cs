
using JoostIT.VFRadarSharpLib.Interfaces;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Mocks
{
    public class TrackUpdateProviderMock : ITrackUpdateProvider
    {
        public event TrackUpdateEventHandler NewUpdate;

        public bool UpdateSuccess { get; set; }

        public List<AircraftTrack> TracksUpdate { get; set; }

        /// <summary>
        /// Prepares an empty and failed update
        /// </summary>
        public TrackUpdateProviderMock()
        {
            TracksUpdate = null;
            UpdateSuccess = false;
        }

        /// <summary>
        /// Raises the NewUpdate event with the data which is prepared in the NexUpdateSuccess and NextUpdate properties
        /// </summary>
        public void RaiseNewUpdate()
        {
            RaiseNewUpdate(new TrackUpdateEventArgs(UpdateSuccess, TracksUpdate));
        }

        public void RaiseNewUpdate(TrackUpdateStimulus stimulus)
        {
            UpdateSuccess = stimulus.IsSuccess;
            TracksUpdate = stimulus.Tracks;

            RaiseNewUpdate();
        }


        private void RaiseNewUpdate(TrackUpdateEventArgs args)
        {
            NewUpdate?.Invoke(this, args);
        }

    }
}

using JoostIT.VFRadarSharpLib.Connection;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class TrackManager : ITrackList
    {
        private readonly Dictionary<int, AircraftTrack> tracks = new Dictionary<int, AircraftTrack>();
        private Boolean? _updateSuccess = null;
        public Boolean UpdateSuccess
        {
            get
            {
                if (_updateSuccess == null)
                {
                    return false;
                }
                else
                {
                    return _updateSuccess.Value;
                }
            }
            set
            {
                if (_updateSuccess != value)
                {
                    _updateSuccess = value;
                    RaiseUpdateSuccessChanged();
                }
            }
        }

        public int Count
        {
            get
            {
                return tracks.Values.Count;
            }
        }


        public AircraftTrack this[int trackId]
        {
            get
            {
                tracks.TryGetValue(trackId, out AircraftTrack track);
                return track;
            }
        }

        public event TrackEventHandler TrackAdded;
        public event TrackEventHandler TrackRemoved;
        public event TrackEventHandler TrackUpdated;
        public event UpdateStateEventHandler UpdateSuccessChanged;

        public TrackManager(ITrackUpdateProvider updateProvider)
        {
            updateProvider.NewUpdate += UpdateProvider_NewUpdate;
        }


        private void UpdateProvider_NewUpdate(object sender, TrackUpdateEventArgs args)
        {
            if (args.IsSuccesfull)
            {
                RemoveOldTracks(args.Tracks);
                AddOrUpdateTracks(args.Tracks);
            }
            else
            {
                RemoveOldTracks(new List<AircraftTrack>());
            }

            UpdateSuccess = args.IsSuccesfull;
        }


        private void AddOrUpdateTracks(List<AircraftTrack> updatedTracks)
        {
            foreach(var updatedTrack in updatedTracks)
            {
                tracks.TryGetValue(updatedTrack.TrackId, out AircraftTrack existingTrack);

                if (existingTrack != null)
                {
                    UpdateExistingTrack(existingTrack, updatedTrack);
                }
                else
                {
                    AddNewTrack(updatedTrack);
                }
            }
        }


        private void AddNewTrack(AircraftTrack updatedTrack)
        {
            AircraftTrack newTrack = new AircraftTrack()
            {
                TrackId = updatedTrack.TrackId,
                State = updatedTrack.State,
                Registration = updatedTrack.Registration,
            };
            tracks.Add(newTrack.TrackId, newTrack);

            RaiseTrackAdded(newTrack);
        }


        private void UpdateExistingTrack(AircraftTrack existingTrack, AircraftTrack updatedTrack)
        {
            Boolean trackUpdated = existingTrack.Update(updatedTrack);
            if (trackUpdated)
            {
                RaiseTrackUpdated(existingTrack);
            }
        }

        private void RemoveOldTracks(List<AircraftTrack> updatedTracks)
        {
            List<AircraftTrack> tracksToRemove = new List<AircraftTrack>();

            foreach(var existing in tracks.Values)
            {
                if(!IsTrackIdInList(existing.TrackId, updatedTracks))
                {
                    tracksToRemove.Add(existing);
                }
            }

            foreach(var trackToRemove in tracksToRemove)
            {
                tracks.Remove(trackToRemove.TrackId);
                RaiseTrackRemoved(trackToRemove);
            }
        }

        private bool IsTrackIdInList(int trackIdToFind, List<AircraftTrack> tracks)
        {
            Boolean found = false;

            foreach(var acTrack in tracks)
            {
                if(acTrack.TrackId == trackIdToFind)
                {
                    found = true;
                    break;
                }
            }

            return found;
        }


        private void RaiseTrackAdded(AircraftTrack track)
        {
            TrackAdded?.Invoke(this, new TrackEventArgs(track));
        }

        private void RaiseTrackRemoved(AircraftTrack track)
        {
            TrackRemoved?.Invoke(this, new TrackEventArgs(track));
        }

        private void RaiseTrackUpdated(AircraftTrack track)
        {
            TrackUpdated?.Invoke(this, new TrackEventArgs(track));
        }

        private void RaiseUpdateSuccessChanged()
        {
            UpdateSuccessChanged?.Invoke(this, new UpdateStateEventArgs(UpdateSuccess));
        }
    }
}

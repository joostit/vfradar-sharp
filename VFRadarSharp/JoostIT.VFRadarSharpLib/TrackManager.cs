
using JoostIT.VFRadarSharpLib.Interfaces;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public class TrackManager : ITrackList, IDisposable
    {
        private Object dictionaryLock = new object();
        private Boolean disposed = false;
        private readonly Dictionary<int, AircraftTrack> tracksById = new Dictionary<int, AircraftTrack>();
        private readonly Dictionary<string, AircraftTrack> tracksByReg = new Dictionary<string, AircraftTrack>();

        public event TrackEventHandler TrackAdded;
        public event TrackEventHandler TrackRemoved;
        public event TrackEventHandler TrackUpdated;
        public event UpdateStateEventHandler UpdateSuccessChanged;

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
            private set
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
                return tracksById.Values.Count;
            }
        }

        public int RegistrationsCount
        {
            get
            {
                return tracksByReg.Values.Count;
            }
        }

        public AircraftTrack this[string registration]
        {
            get
            {
                lock (dictionaryLock)
                {
                    tracksByReg.TryGetValue(registration, out AircraftTrack track);
                    return track;
                }
            }
        }


        public AircraftTrack this[int trackId]
        {
            get
            {
                lock (dictionaryLock)
                {
                    tracksById.TryGetValue(trackId, out AircraftTrack track);
                    return track;
                }
            }
        }


        public TrackManager(ITrackUpdateProvider updateProvider)
        {
            updateProvider.NewUpdate += UpdateProvider_NewUpdate;
        }


        private void UpdateProvider_NewUpdate(object sender, TrackUpdateEventArgs args)
        {
            UpdateSuccess = args.IsSuccesfull;
            if (UpdateSuccess)
            {
                RemoveOldTracks(args.Tracks);
                AddOrUpdateTracks(args.Tracks);
            }
            else
            {
                RemoveOldTracks(new List<AircraftTrack>());
            }
        }


        private void AddOrUpdateTracks(List<AircraftTrack> updatedTracks)
        {
            foreach (var updatedTrack in updatedTracks)
            {
                lock (dictionaryLock)
                {
                    tracksById.TryGetValue(updatedTrack.TrackId, out AircraftTrack existingTrack);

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
        }


        private void AddNewTrack(AircraftTrack updatedTrack)
        {
            AircraftTrack newTrack = new AircraftTrack()
            {
                TrackId = updatedTrack.TrackId,
                State = updatedTrack.State,
                Registration = updatedTrack.Registration,
            };
            AddTrackToDictionaries(updatedTrack);

            RaiseTrackAdded(newTrack);
        }


        private void AddTrackToDictionaries(AircraftTrack newTrack)
        {
            lock (dictionaryLock)
            {
                tracksById.Add(newTrack.TrackId, newTrack);
                if (newTrack.HasRegistration)
                {
                    if (!tracksByReg.ContainsKey(newTrack.Registration))
                    {
                        tracksByReg.Add(newTrack.Registration, newTrack);
                    }
                }
            }
        }

        private void RemoveTrackFromDictionaries(AircraftTrack toRemove)
        {
            lock (dictionaryLock)
            {
                tracksById.Remove(toRemove.TrackId);

                if (toRemove.HasRegistration && tracksByReg.ContainsKey(toRemove.Registration))
                {
                    tracksByReg.Remove(toRemove.Registration);
                }
            }
        }


        private void UpdateRegistrationInDictionaries(AircraftTrack updated, String oldRegistration)
        {
            lock (dictionaryLock)
            {
                // First remove any previous registration entry
                if (!String.IsNullOrWhiteSpace(oldRegistration))
                {
                    if (tracksByReg.ContainsKey(oldRegistration))
                    {
                        tracksByReg.Remove(oldRegistration);
                    }
                }

                // Add the new registration if applicable
                if (updated.HasRegistration)
                {
                    if (!tracksByReg.ContainsKey(updated.Registration))
                    {
                        tracksByReg.Add(updated.Registration, updated);
                    }
                }
            }
        }


        private void UpdateExistingTrack(AircraftTrack existingTrack, AircraftTrack updatedTrack)
        {
            String oldReg = existingTrack.Registration;
            TrackProperties updatedProperties = existingTrack.Update(updatedTrack);
            if (updatedProperties != TrackProperties.None)
            {
                if (updatedProperties.HasFlag(TrackProperties.Registration))
                {
                    UpdateRegistrationInDictionaries(existingTrack, oldReg);
                }

                RaiseTrackUpdated(existingTrack, updatedProperties);
            }
        }

        private void RemoveOldTracks(List<AircraftTrack> updatedTracks)
        {
            List<AircraftTrack> tracksToRemove = new List<AircraftTrack>();
            lock (dictionaryLock)
            {
                foreach (var existing in tracksById.Values)
                {
                    if (!IsTrackIdInList(existing.TrackId, updatedTracks))
                    {
                        tracksToRemove.Add(existing);
                    }
                }

                foreach (var trackToRemove in tracksToRemove)
                {
                    RemoveTrackFromDictionaries(trackToRemove);
                    RaiseTrackRemoved(trackToRemove);
                }
            }
        }

        private bool IsTrackIdInList(int trackIdToFind, List<AircraftTrack> tracks)
        {
            Boolean found = false;

            foreach (var acTrack in tracks)
            {
                if (acTrack.TrackId == trackIdToFind)
                {
                    found = true;
                    break;
                }
            }

            return found;
        }

        private void RaiseTrackAdded(AircraftTrack track)
        {
            TrackAdded?.Invoke(this, new TrackEventArgs(track, track.GetProperties()));
        }

        private void RaiseTrackRemoved(AircraftTrack track)
        {
            TrackRemoved?.Invoke(this, new TrackEventArgs(track, track.GetProperties()));
        }

        private void RaiseTrackUpdated(AircraftTrack track, TrackProperties properties)
        {
            TrackUpdated?.Invoke(this, new TrackEventArgs(track, properties));
        }

        private void RaiseUpdateSuccessChanged()
        {
            UpdateSuccessChanged?.Invoke(this, new UpdateStateEventArgs(UpdateSuccess));
        }

        /// <summary>
        /// returns a copy of the internal list with tracks
        /// </summary>
        /// <returns></returns>
        public List<AircraftTrack> GetCollectionCopy()
        {
            lock (dictionaryLock)
            {
                return new List<AircraftTrack>(tracksById.Values);
            }
        }


        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    lock (dictionaryLock)
                    {
                        tracksById.Clear();
                        tracksByReg.Clear();
                    }

                    TrackAdded = null;
                    TrackRemoved = null;
                    TrackUpdated = null;
                    UpdateSuccessChanged = null;
                }
            }
            //dispose unmanaged resources
            disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

    }
}

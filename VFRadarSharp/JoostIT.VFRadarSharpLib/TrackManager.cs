
using JoostIT.VFRadarSharpLib.Interfaces;
using JoostIT.VFRadarSharpLib.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    /// <summary>
    /// Manages Aircraft tracks, their updates, and accessing them
    /// </summary>
    public class TrackManager : ITrackList, IDisposable
    {
        private Object dictionaryLock = new object();
        private Boolean disposed = false;
        private readonly Dictionary<int, AircraftTrack> tracksById = new Dictionary<int, AircraftTrack>();
        private readonly Dictionary<AircraftRegistration, AircraftTrack> tracksByReg = new Dictionary<AircraftRegistration, AircraftTrack>();
        private Boolean? _updateSuccess = null;

        /// <summary>
        /// Gets raised when a track has been added
        /// </summary>
        public event TrackEventHandler TrackAdded;

        /// <summary>
        /// Gets raised when a track has been removed
        /// </summary>
        public event TrackEventHandler TrackRemoved;

        /// <summary>
        /// Gets raised when a track has updated data
        /// </summary>
        public event TrackEventHandler TrackUpdated;

        /// <summary>
        /// Gets raised when the connection state changed
        /// </summary>
        public event UpdateStateEventHandler ConnectionStateChanged;

        /// <summary>
        /// Gets whether the last update was successfull
        /// </summary>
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

        /// <summary>
        /// Gets the total number of tracks
        /// </summary>
        public int Count
        {
            get
            {
                return tracksById.Values.Count;
            }
        }

        /// <summary>
        /// Gets the number of tracks with a valid aircraft registration
        /// </summary>
        public int RegistrationsCount
        {
            get
            {
                return tracksByReg.Values.Count;
            }
        }

        /// <summary>
        /// Gets a specific track by its registration
        /// </summary>
        /// <param name="registration"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Gets a specific track by its registration
        /// </summary>
        /// <param name="registration"></param>
        /// <returns></returns>
        public AircraftTrack this[AircraftRegistration registration]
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

        /// <summary>
        /// Gets a track by its TrackID
        /// </summary>
        /// <param name="trackId"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="updateProvider">The data source for getting updates</param>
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
            AircraftTrack oldTrack = existingTrack.CreateClone();

            TrackProperties updatedProperties = existingTrack.Update(updatedTrack);
            if (updatedProperties != TrackProperties.None)
            {
                if (updatedProperties.HasFlag(TrackProperties.Registration))
                {
                    UpdateRegistrationInDictionaries(existingTrack, oldTrack.Registration);
                }

                RaiseTrackUpdated(existingTrack, oldTrack, updatedProperties);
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

        private void RaiseTrackUpdated(AircraftTrack track, AircraftTrack oldTrack, TrackProperties properties)
        {
            TrackUpdated?.Invoke(this, new TrackEventArgs(track, oldTrack, properties));
        }

        private void RaiseUpdateSuccessChanged()
        {
            ConnectionStateChanged?.Invoke(this, new UpdateStateEventArgs(UpdateSuccess));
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

        /// <summary>
        /// Disposes this object
        /// </summary>
        /// <param name="disposing"></param>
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
                    ConnectionStateChanged = null;
                }
            }
            //dispose unmanaged resources
            disposed = true;
        }

        /// <summary>
        /// Disposes this object
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

    }
}

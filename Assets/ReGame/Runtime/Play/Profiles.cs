using System;
using System.IO;
using System.Threading;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    internal sealed class Profiles
    {
        private const int SharingViolation = unchecked((int)0x80070020);
        private const int LockViolation = unchecked((int)0x80070021);
        private const int CannotRemoveReplaced = unchecked((int)0x80070497);
        private static readonly int[] RetryDelaysMs = { 1,3,8 };
        private const int RetrySeconds = 2;
        public const int Count = 3;
        private readonly IslandStore[] stores = new IslandStore[Count];
        public readonly Profile[] Preview = new Profile[Count];
        public readonly LoadState[] State = new LoadState[Count];
        public int Active { get; private set; } = -1;
        public int Recent { get; private set; } = -1;
        public bool Failed { get; private set; }
        public bool ChangedElsewhere { get; private set; }
        public Adventure Current { get; private set; }
        public int SlotToArchive { get; set; }
        private long nextSave, nextProduction;
        private int lastRevision;

        public Profiles(string directory)
        {
            for (int i = 0; i < Count; i++)
                stores[i] = new IslandStore(Path.Combine(directory, $"Island-{i+1}"),
                    p => JsonUtility.ToJson(p), JsonUtility.FromJson<Profile>);
            Refresh();
        }

        public void Refresh()
        {
            Recent = -1;
            for (int i = 0; i < Count; i++)
            {
                State[i] = stores[i].Load(out Preview[i]);
                if (Preview[i] != null && (Recent < 0 || Preview[i].Saved > Preview[Recent].Saved)) Recent = i;
            }
        }

        public int FirstEmpty => Array.IndexOf(State, LoadState.Empty);
        public int Spare
        {
            get
            {
                for (int i = 0; i < Count; i++) if (i != Active && State[i] == LoadState.Empty) return i;
                return -1;
            }
        }
        public bool Available(int slot) => State[slot] == LoadState.Empty ||
            State[slot] == LoadState.Ready || State[slot] == LoadState.Recovered;

        public bool Open(int slot, long now, out int earnings)
        {
            earnings = 0;
            if (Current != null || slot < 0 || slot >= Count) return false;
            State[slot] = stores[slot].Load(out Preview[slot]);
            if (!Available(slot)) return false;
            Active = slot;
            Current = Preview[slot] == null ? new Adventure(now) : new Adventure(Preview[slot]);
            earnings = Current.Produce(now);
            Flush(now);
            return true;
        }

        public bool Archive(int slot)
        {
            if (Current != null) return false;
            try
            {
                stores[slot].Archive();
                Refresh();
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Archive failed. " + e.GetType().Name);
                return false;
            }
        }

        public void Tick(long now)
        {
            if (Current == null) return;
            if (now != nextProduction)
            {
                nextProduction = now;
                Current.Produce(now);
            }
            // A clock correction should not disable periodic saves until the old date comes around.
            if (now >= nextSave || now < nextSave - Rules.AutosaveSeconds)
            {
                nextSave = now + Rules.AutosaveSeconds;
                if (Failed || lastRevision != Current.Revision) Flush(now);
            }
        }

        private static bool Temporary(Exception e) => e is IOException &&
            e.HResult is SharingViolation or LockViolation or CannotRemoveReplaced;

        private static void Commit(IslandStore store, Profile snapshot)
        {
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    store.Save(snapshot);
                    return;
                }
                catch (IOException e) when (attempt < RetryDelaysMs.Length && Temporary(e))
                {
                    // Retry the complete transaction, including the lock and the stale-writer check.
                    Thread.Sleep(RetryDelaysMs[attempt]);
                }
            }
        }

        private static bool WriteError(Exception e) => e is IOException || e is UnauthorizedAccessException ||
            e is InvalidOperationException || e is ArgumentException;

        private void MarkSaved(long now)
        {
            nextSave = now+Rules.AutosaveSeconds;
            lastRevision = Current.Revision;
            Failed = ChangedElsewhere = false;
        }

        public bool Flush(long now)
        {
            if (Current == null) return true;
            try
            {
                Current.Produce(now);
                Commit(stores[Active],Current.Snapshot(now));
                MarkSaved(now);
                return true;
            }
            catch (Exception e) when (WriteError(e))
            {
                Debug.LogWarning($"Cannot write island. {e.GetType().Name} ({e.HResult:X8})");
                Failed = true;
                ChangedElsewhere = e is IslandChangedException;
                nextSave = now+(Temporary(e) ? RetrySeconds : Rules.AutosaveSeconds);
                return false;
            }
        }

        /// <summary>Switch to an empty slot only after its first save succeeds. Never refresh the active writer here.</summary>
        public bool SaveCopy(int slot, long now)
        {
            if (!Failed || Current == null || slot == Active || slot < 0 || slot >= Count) return false;
            State[slot] = stores[slot].Load(out Preview[slot]);
            if (State[slot] != LoadState.Empty) return false;
            try
            {
                Current.Produce(now);
                Commit(stores[slot],Current.Snapshot(now));
                int other = Active;
                Active = slot;
                MarkSaved(now);
                State[other] = stores[other].Load(out Preview[other]);
                return true;
            }
            catch (Exception e) when (WriteError(e))
            {
                Debug.LogWarning($"Cannot write island. Copy: {e.GetType().Name} ({e.HResult:X8})");
                return false;
            }
        }

        public bool Close(long now)
        {
            if (!Flush(now)) return false;
            int latest = Active;
            Current = null;
            Active = -1;
            Refresh();
            if (Preview[latest] != null) Recent = latest;
            return true;
        }
    }
}

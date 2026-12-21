using System;
using System.IO;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    internal sealed class Profiles
    {
        public const int Count = 3;
        private readonly IslandStore[] stores = new IslandStore[Count];
        public readonly Profile[] Preview = new Profile[Count];
        public readonly LoadState[] State = new LoadState[Count];
        public int Active { get; private set; } = -1;
        public int Recent { get; private set; } = -1;
        public bool Failed { get; private set; }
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

        public bool Flush(long now)
        {
            if (Current == null) return true;
            nextSave = now + Rules.AutosaveSeconds;
            try
            {
                Current.Produce(now);
                stores[Active].Save(Current.Snapshot(now));
                lastRevision = Current.Revision;
                Failed = false;
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException ||
                e is InvalidOperationException || e is ArgumentException)
            {
                Debug.LogWarning("Cannot write island. " + e.GetType().Name);
                Failed = true;
                return false;
            }
        }

        public bool Close(long now)
        {
            if (!Flush(now)) return false;
            Current = null;
            Active = -1;
            Refresh();
            return true;
        }
    }
}

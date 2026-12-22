using System;
using System.Threading;
using System.Threading.Tasks;
using ReGame.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ReGame
{
    /// <summary>Owns generated audio, two music decks, local ambience and a bounded pool of one-shots.</summary>
    internal sealed partial class Soundscape : IDisposable
    {
        private readonly AudioClip[] clips = new AudioClip[Enum.GetValues(typeof(Cue)).Length];
        private readonly AudioSource[] voices = new AudioSource[16];
        private readonly double[] next;
        private readonly System.Random variation = new System.Random(828);
        private readonly AudioSource breeze, gust, portal, flame, fountain;
        private readonly CancellationTokenSource stopping = new CancellationTokenSource();
        private AudioSource current, previous;
        private Region? playing;
        private Region requested;
        private Task<float[]> rendering;
        private float fade, music, nature = 4, duck;
        private int voice;
        private bool failed;

        public Soundscape(Transform parent)
        {
            var root = Art.Node(parent,"Soundscape").gameObject;
            AudioSource MakeSource(int priority)
            {
                var source = root.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0;
                source.priority = priority;
                source.volume = 0;
                return source;
            }

            AudioSource Loop(Cue cue, float pitch = 1, float pan = 0)
            {
                var source = MakeSource(183);
                source.clip = clips[(int)cue];
                source.pitch = pitch;
                source.panStereo = pan;
                source.loop = true;
                source.Play();
                return source;
            }

            next = new double[clips.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                Cue id = (Cue)i;
                clips[i] = Clip(id.ToString(),SoundDesign.Effect(id),1);
            }
            current = MakeSource(32);
            previous = MakeSource(32);
            current.loop = previous.loop = true;
            for (int i = 0; i < voices.Length; i++) voices[i] = MakeSource(97);
            breeze = Loop(Cue.Wind,1,-.36f);
            gust = Loop(Cue.Wind,.764f,.43f);
            portal = Loop(Cue.Gate);
            flame = Loop(Cue.Fire);
            fountain = Loop(Cue.Spring);
            StartMusic(Region.Home);
        }

        private static AudioClip Clip(string label, float[] pcm, int channels)
        {
            var clip = AudioClip.Create(label,pcm.Length/channels,channels,Wave.Rate,false);
            if (!clip.SetData(pcm,0)) Debug.LogError("Cannot set audio data for " + label);
            return clip;
        }

        private void StartMusic(Region zone)
        {
            requested = zone;
            CancellationToken token = stopping.Token;
            rendering = Task.Run(() => Score.Render(zone,token),token);
        }

        private static void Release(AudioSource deck)
        {
            if (!deck.clip) return;
            var clip = deck.clip;
            deck.Stop();
            deck.clip = null;
            Object.Destroy(clip);
        }

        private void ChangeTrack(Region zone)
        {
            if (failed) return;
            if (rendering != null && rendering.IsCompleted)
            {
                if (rendering.IsFaulted)
                {
                    failed = true;
                    Debug.LogException(rendering.Exception.GetBaseException());
                }
                else if (zone == requested && !rendering.IsCanceled)
                {
                    Release(previous);
                    (current,previous) = (previous,current);
                    current.clip = Clip("Windrest / " + zone,rendering.Result,2);
                    current.volume = fade = 0;
                    current.Play();
                    playing = zone;
                }
                rendering = null;
            }
            if (playing != zone && rendering == null && !failed) StartMusic(zone);
        }

        public void Sound(Cue id, float gain = 1, float pan = 0, float pitch = 1)
        {
            int index = (int)id;
            double now = AudioSettings.dspTime;
            if (next[index] > now) return;
            next[index] = now + (id == Cue.Denied ? .33 : id == Cue.Melody ? 4.5 : id == Cue.Bell ? .2 : .054);
            if (id is Cue.Melody or Cue.Bell) duck = id == Cue.Bell ? 1.25f : 4;
            if (id == Cue.Toll)
            {
                StopToll();
                duck = 7;
            }
            if (id is Cue.Warning or Cue.Alert or Cue.Hurt) duck = .74f;
            if (id is Cue.Progress or Cue.Win) duck = 1.56f;

            // Reuse an idle source before ever interrupting an audible effect.
            int chosen = voice;
            for (int i = 0; i < voices.Length; i++)
            {
                int indexToTry = (voice+i)%voices.Length;
                if (voices[indexToTry].isPlaying) continue;
                chosen = indexToTry;
                break;
            }
            var source = voices[chosen];
            voice = (chosen+1)%voices.Length;
            source.clip = clips[index];
            source.panStereo = Mathf.Clamp(pan,-1,1);
            source.volume = Mathf.Clamp01(gain);
            bool fixedPitch = id is Cue.Progress or Cue.Win or Cue.Upgrade or Cue.Travel or Cue.Turn or Cue.Take
                or Cue.Bell or Cue.Melody or Cue.Toll;
            source.pitch = pitch*(fixedPitch ? 1 : .943f+.114f*(float)variation.NextDouble());
            source.Play();
        }

        public void StopToll()
        {
            foreach (var source in voices)
                if (source.clip == clips[(int)Cue.Toll] && source.isPlaying)
                {
                    source.Stop();
                    duck = 0;
                }
        }

        public void Threat(Enemy enemy, Hero hero, bool charging)
        {
            Vector3 delta = (enemy.Position-hero.Position).Flat();
            float pan = Vector3.Dot(delta.normalized,Vector3.Cross(Vector3.up,hero.Facing))*.72f;
            float gain = Mathf.Lerp(1,.41f,delta.magnitude/18);
            bool heavy = enemy.Kind is Beast.Warden or Beast.Guard or Beast.Leviathan;
            bool ranged = enemy.Move is Pattern.Orb or Pattern.Spiral or Pattern.Shards;
            Cue cue = charging ? heavy ? Cue.Alert : Cue.Warning : ranged ? Cue.Shot : Cue.Quake;
            if (!charging && enemy.Kind == Beast.Leviathan && !ranged) cue = Cue.Roar;
            Sound(cue,gain*(charging || heavy ? 1 : .59f),pan,heavy ? .92f : 1.1f);
        }

        public void Tick(float dt, Level level, Hero hero, Page page, int volume, bool fighting, bool night,
            bool boost = false)
        {
            Region zone = level.Zone;
            ChangeTrack(zone);
            bool result = page is Page.Victory or Page.Down or Page.FlightResults;
            float target = volume*.1f*(result ? .3f : duck > 0 ? .57f : fighting ? .83f : 1);
            duck = Mathf.Max(0,duck-dt);
            music = Mathf.MoveTowards(music,target,dt*(target < music ? 2.9f : 1.1f));
            fade = Mathf.Min(1,fade+dt*.91f);
            current.volume = music*fade;
            previous.volume = music*(1-fade);
            if (fade == 1) Release(previous);

            bool flying = page == Page.Flight;
            float bed = flying ? (boost ? 2.27f : 1.62f) : page == Page.Play ? 1 : .49f;
            float wind = (zone is Region.Vault or Region.Tideforge ? .13f : .29f)*bed;
            gust.pitch = Mathf.MoveTowards(gust.pitch,flying ? (boost ? 1.57f : 1.09f) : .764f,dt*1.43f);
            breeze.volume = Mathf.MoveTowards(breeze.volume,wind,dt*.86f);
            gust.volume = breeze.volume*.82f;
            Local(portal,level.Portal.gameObject.activeSelf ? level.Gate : (Vector3?)null,8,.37f);
            Local(flame,level.Campfire,7,.46f);
            if (zone == Region.Tideforge)
            {
                fountain.volume = Mathf.MoveTowards(fountain.volume,bed*.21f,dt*.52f);
                fountain.panStereo = 0;
            }
            else Local(fountain,level.FountainCenter,12,.41f);
            nature -= dt;
            if (nature <= 0)
            {
                nature = (float)variation.NextDouble()*13+6;
                if (!fighting && !flying && zone is not (Region.Vault or Region.Tideforge))
                    Sound(night ? Cue.Cricket : Cue.Birds,.46f*bed,(float)variation.NextDouble()*1.6f-.8f,
                        .81f+.33f*(float)variation.NextDouble());
            }

            void Local(AudioSource source, Vector3? point, float radius, float intensity)
            {
                float amount = 0;
                if (point.HasValue && page == Page.Play)
                {
                    var delta = (point.Value-hero.Position).Flat();
                    source.panStereo = Vector3.Dot(delta.normalized,Vector3.Cross(Vector3.up,hero.Facing))*.67f;
                    amount = Mathf.SmoothStep(0,intensity,1-delta.magnitude/radius);
                }
                source.volume = Mathf.MoveTowards(source.volume,amount,dt*1.3f);
            }
        }

        public void Dispose()
        {
            stopping.Cancel();
            stopping.Dispose();
            Release(current);
            Release(previous);
            foreach (var clip in clips) Object.Destroy(clip);
        }
    }
}

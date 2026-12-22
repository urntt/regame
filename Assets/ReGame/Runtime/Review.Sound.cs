#if REGAME_QA
using System;
using System.Collections;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    internal sealed partial class Soundscape
    {
        public bool Settled(Region region) =>
            playing == region && current.isPlaying && !previous.clip && fade == 1;
        public AudioSource ScorePlayer => current;
        public AudioClip[] Effects => clips;
        public float PortalGain => portal.volume;
        public float LastPan => voices[(voice+voices.Length-1)%voices.Length].panStereo;
    }

    public sealed partial class GameApp
    {
        private static bool Measure(AudioClip clip, bool score)
        {
            if (!clip || clip.frequency != Wave.Rate || clip.channels != (score ? 2 : 1)) return false;
            var buffer = new float[clip.samples*clip.channels];
            if (!clip.GetData(buffer,0)) return false;
            float peak = 0;
            double power = 0, separation = 0;
            for (int i = 0; i < buffer.Length; i++)
            {
                float sample = buffer[i];
                peak = Math.Max(peak,Math.Abs(sample));
                power += sample*sample;
                if (score && i%2 == 0)
                {
                    double side = sample-buffer[i+1];
                    separation += side*side;
                }
            }
            double rms = Math.Sqrt(power/buffer.Length);
            if (!score) return peak <= .361f && rms > .001;
            Debug.Log($"ReGame: {clip.name} {clip.length:F2}s peak {peak:F3} RMS {rms:F4}");
            return clip.length > 55 && peak <= .551f && rms > .046 && separation/power > .0001 &&
                Math.Abs(buffer[0]-buffer[buffer.Length-2]) < .001f && Math.Abs(buffer[1]-buffer[buffer.Length-1]) < .001f;
        }

        private IEnumerator WaitForSong(Region zone)
        {
            float start = Time.realtimeSinceStartup;
            while (!sounds.Settled(zone) && Time.realtimeSinceStartup-start < 8) yield return null;
            Require(sounds.Settled(zone),"audio crossfade " + zone);
            Require(Measure(sounds.ScorePlayer.clip,true),"score levels and loop seam " + zone);
        }

        private IEnumerator SoundReview()
        {
            Require(AudioListener.volume == 0,"isolated silent audio test");
            foreach (Cue cue in Enum.GetValues(typeof(Cue)))
                Require(Measure(sounds.Effects[(int)cue],false),"audio buffer " + cue);
            yield return WaitForSong(Region.Home);
            int start = sounds.ScorePlayer.timeSamples;
            yield return new WaitForSecondsRealtime(.26f);
            Require(sounds.ScorePlayer.timeSamples > start,"audio transport advances");
            Require(sounds.PortalGain == 0,"no gate hum away from the portal");
            hero.Warp(level.Gate+Vector3.forward*2);
            yield return new WaitForSecondsRealtime(.44f);
            Require(sounds.PortalGain > .21f,"gate audible nearby");
            Travel(Region.Harbor);
            yield return WaitForSong(Region.Harbor);
            Travel(Region.Wilds);
            yield return WaitForSong(Region.Wilds);
            var left = encounter.Nearest(new Vector3(-14,0,-20),Beast.Moss);
            float before = sounds.ScorePlayer.volume;
            sounds.Threat(left,hero,true);
            Require(sounds.LastPan < -.10f,"warning on the left");
            yield return new WaitForSecondsRealtime(.24f);
            Require(sounds.ScorePlayer.volume < before*.8f,"warnings lower music");
            Travel(Region.Vault);
            yield return WaitForSong(Region.Vault);
            game.Loot(Beast.Guard,out _,out _,out _);
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,6710));
            Travel(Region.Tideforge);
            yield return WaitForSong(Region.Tideforge);
            Back();
            yield return Click(ActionId.Options);
            for (int i = prefs.Music; i > 0; i--) yield return Click(new ActionKey(ActionId.Music,-1));
            yield return new WaitForSecondsRealtime(.4f);
            Require(prefs.Music == 0 && sounds.ScorePlayer.volume == 0 && AudioListener.volume == 0,"music slider reaches zero");
            yield return Click(new ActionKey(ActionId.Music,1));
            yield return new WaitForSecondsRealtime(.19f);
            Require(sounds.ScorePlayer.volume > 0,"music slider restores audio");
            Travel(Region.Harbor);
            yield return null;
            Travel(Region.Wilds);
            yield return null;
            Travel(Region.Home);
            yield return WaitForSong(Region.Home);
        }
    }
}
#endif

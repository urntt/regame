using System;
using UnityEngine;

namespace ReGame
{
    /// <summary>Local to one installation. Older JSON may omit any newly added options.</summary>
    [Serializable]
    internal sealed class Preferences
    {
        private const string Name = "Windrest.Preferences.1";
        public const int DefaultCap = 120;
        private static readonly int[] Caps = { 30, 60, 90, DefaultCap, 144, 165, 240, 0 };
        private readonly bool isolated;
        private readonly bool han;
        public bool English, Hints = true, InvertY, LeftShoulder, Numbers = true;
        [SerializeField] private string letters;
        public KeyMap Keyboard { get; private set; } = KeyMap.Standard;
        public int Volume = 7, Music = 5, Look = 5, Fov = 68, Sway = 5, Quality = 2, FrameCap = DefaultCap, Reticle;

        public Preferences(bool test, bool chinese)
        {
            isolated = test;
            han = chinese;
            if (!isolated && PlayerPrefs.HasKey(Name))
            {
                try { Restore(PlayerPrefs.GetString(Name)); }
                catch (ArgumentException) { Debug.LogWarning("Resetting unreadable preferences."); }
            }
            Validate();
        }

        internal void Restore(string json)
        {
            JsonUtility.FromJsonOverwrite(json,this);
            Validate();
        }

        private void Validate()
        {
            if (!han) English = true;
            Volume = Slider(ActionId.Volume).Clamped;
            Music = Slider(ActionId.Music).Clamped;
            Look = Slider(ActionId.Sensitivity).Clamped;
            Fov = Slider(ActionId.ViewAngle).Clamped;
            Sway = Slider(ActionId.Motion).Clamped;
            Quality = Mathf.Clamp(Quality,0,2);
            Reticle = Mathf.Clamp(Reticle,0,2);
            if (Array.IndexOf(Caps,FrameCap) < 0) FrameCap = DefaultCap;
            Keyboard = KeyMap.Restore(letters);
        }

        public void SetLayout(KeyMap next)
        {
            Keyboard = next;
            letters = next.Letters;
            Store();
        }

        internal readonly struct Range
        {
            private readonly int value, min, max;
            public Range(int current, int low, int high) { value = current; min = low; max = high; }
            public int Clamped => Mathf.Clamp(value,min,max);
            public float Fraction => Mathf.InverseLerp(min,max,value);
            public int Relative(int steps) => Mathf.Clamp(value+steps,min,max);
            public int StepsTo(float fraction) => Mathf.RoundToInt(Mathf.Lerp(min,max,fraction))-value;
        }

        public Range Slider(ActionId id) => id switch
        {
            ActionId.Volume => new Range(Volume,0,10),
            ActionId.Music => new Range(Music,0,10),
            ActionId.Sensitivity => new Range(Look,1,12),
            ActionId.ViewAngle => new Range(Fov,55,92),
            ActionId.Motion => new Range(Sway,0,10),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };

        public void Change(ActionKey key)
        {
            int d = key.Value;
            switch (key.Id)
            {
                case ActionId.Language: English = !han || !English; break;
                case ActionId.Volume: Volume = Slider(key.Id).Relative(d); break;
                case ActionId.Music: Music = Slider(key.Id).Relative(d); break;
                case ActionId.Sensitivity: Look = Slider(key.Id).Relative(d); break;
                case ActionId.ViewAngle: Fov = Slider(key.Id).Relative(d); break;
                case ActionId.Motion: Sway = Slider(key.Id).Relative(d); break;
                case ActionId.Quality: Quality = (Quality + d + 3) % 3; break;
                case ActionId.Reticle: Reticle = (Reticle + d + 3) % 3; break;
                case ActionId.Pacing:
                    FrameCap = Caps[(Array.IndexOf(Caps,FrameCap)+d+Caps.Length)%Caps.Length];
                    break;
                case ActionId.Invert: InvertY = !InvertY; break;
                case ActionId.Shoulder: LeftShoulder = !LeftShoulder; break;
                case ActionId.Numbers: Numbers = !Numbers; break;
                case ActionId.Window:
                    if (!isolated)
                    {
                        if (Screen.fullScreen)
                            Screen.SetResolution(Mathf.Min(1600,Screen.currentResolution.width * 4 / 5),
                                Mathf.Min(900,Screen.currentResolution.height * 4 / 5),FullScreenMode.Windowed);
                        else Screen.SetResolution(Screen.currentResolution.width,Screen.currentResolution.height,
                            FullScreenMode.FullScreenWindow);
                    }
                    break;
                case ActionId.Hints: Hints = !Hints; break;
            }
        }

        internal void ApplyPacing()
        {
            int sync = FrameCap == 0 ? 1 : 0;
            int cap = sync == 1 ? -1 : FrameCap;
            if (QualitySettings.vSyncCount != sync) QualitySettings.vSyncCount = sync;
            if (Application.targetFrameRate != cap) Application.targetFrameRate = cap;
        }

        public void Apply(Hero hero, Atmosphere sky)
        {
            hero.Sensitivity = .045f + .014f * Look;
            hero.FieldOfView = Fov;
            hero.Motion = Sway * .125f;
            hero.LeftShoulder = LeftShoulder;
            sky.Quality(Quality);
            if (isolated) return;
            ApplyPacing();
            AudioListener.volume = Volume * .10f;
        }

        public void Store()
        {
            if (isolated) return;
            PlayerPrefs.SetString(Name,JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
    }
}

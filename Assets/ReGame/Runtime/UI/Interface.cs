using System;
using System.Collections.Generic;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum Page
    {
        Title, Slots, Archive, Options, Play, Pause, Journal, Map, Craft, Shop, Storage, Workshop,
        Manual, Down, Victory, Quit, Reset, Rest, Relay, Photo, Beacon, Overlook,
        Hangar, Flight, FlightPause, FlightResults, Atlas, Fitting, Story, Prism, Festival, Gallery, Exhibit, TideChart, Controls
    }

    internal enum ActionId
    {
        None, Begin, Slots, EnterSlot, Archive, ConfirmArchive, Options, Resume, Back, Home, ReturnToTitle,
        Quit, ConfirmQuit, Language, Volume, Music, Sensitivity, ViewAngle, Motion, Quality, Pacing, Invert, Shoulder, Reticle, Numbers, Hints, Window,
        Defaults, Journal, Tab, Item, Eat, Gear, Relic, Destination, Difficulty, Travel, Recipe, Craft, Buy, Sell,
        Transfer, Quantity, Collect, Upgrade, Manual, GuidePage, StudyItem, StudyAction, StudyFinish, Respawn, Retry, Track, Camera, Pin,
        SelectChime, GuideChime, Ray, Song, RestAt, CollectAll, RetrySave, SaveCopy,
        SelectOrder, Fulfill, SelectSignal, Admire,
        TakeOff, PilotStyle, RetryFlight, Land, FlightPhoto, Atlas, GlobalMap, MapLayer, FollowMark, ClearMark,
        Batch, Packing, Pack, Fitting, TryBlade, TryCoat, TryRelic, ApplySet, ResetSet, Portrait,
        Listen, SeekKeeper, OpenPrism, TurnMirror, RestoreDials, ClockHint, RingClock, EndFestival, Angle,
        SelectStamp, StampGuide, FindMill, BrowseExhibit, ChooseRoom, ChangeArt,
        Controls, CaptureKey, CancelBinding, SwapKeys, ResetKeys, ConfirmKeys
    }

    internal readonly struct ActionKey : IEquatable<ActionKey>
    {
        public readonly ActionId Id;
        public readonly int Value;
        public ActionKey(ActionId id, int value = 0) { Id = id; Value = value; }
        public bool Equals(ActionKey other) => Id == other.Id && Value == other.Value;
        public static implicit operator ActionKey(ActionId id) => new ActionKey(id);
    }

    internal enum FontFace { Body, Title, Roman }

    /// <summary>Pixel-aligned 2D primitives shared by menus and the live HUD. No actions occur during repaint.</summary>
    internal sealed class Interface : IDisposable
    {
        public static readonly Color
            Ivory = C(0xfff7df), Snow = C(0xf5fcff), Muted = C(0xadc9cb), Pearl = C(0xd6e8e5),
            Faint = C(0x86a9b0), Honey = C(0xffd476), Pale = C(0xffe7ac), Sea = C(0x71efd2),
            Sunset = C(0xff9678), Ice = C(0x87dbff), Plum = C(0xe0b1ff), PaleGreen = C(0xb7eb88),
            SlateBlue = C(0x0d2234), Navy = C(0x071928), Depth = C(0x05121f),
            Panel = C(0x0c2536,247), ShadeColor = C(0x071b2c,215),
            Divider = C(0xabcfcf,65), Edge = C(0xe0c794,154), Glass = C(0x83cfcd,22),
            Hover = C(0x409f9a,123), Active = C(0x256563), TextShade = C(0x031129,169);

        private readonly struct Target
        {
            public readonly Rect Bounds;
            public readonly ActionKey Action;
            public Target(Rect bounds, ActionKey action) { Bounds = bounds; Action = action; }
        }

        private readonly List<Target> targets = new List<Target>(80);
        private readonly Glyphs glyphs = new Glyphs();
        private readonly Texture2D left, top, bottom, right, darken;
        private readonly Font[] fonts;
        private readonly Dictionary<int, GUIStyle> styles = new Dictionary<int, GUIStyle>();
        private readonly GUIContent label = new GUIContent();
        private Vector2 pointer;
        public Vector2 Pointer => pointer;
        private bool keyboard;
        private ActionKey selected;
        public bool Han { get; }
        public float W { get; private set; }
        public float H { get; private set; }
        public float X => W * 0.5f;
        public float Y => H * 0.5f;
        public float Scale { get; private set; }
        public float Alpha = 1;
        public ActionKey Hot { get; private set; }

        public Interface()
        {
            fonts = new[]
            {
                Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei",
                    "Noto Sans SC", "DengXian", "Segoe UI", "Arial" }, 20),
                Font.CreateDynamicFontFromOSFont(new[] { "KaiTi", "STKaiti", "SimSun",
                    "Microsoft YaHei", "Noto Serif SC", "Georgia" }, 80),
                Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Cambria", "Times New Roman" }, 34)
            };
            Han = fonts[0] && fonts[0].HasCharacter('风');
            left = Ramp(false, false);
            right = Ramp(false, true);
            top = Ramp(true, false);
            bottom = Ramp(true, true);
            darken = Ramp(false, false, true);
            Resize();
        }

        private static Texture2D Ramp(bool vertical, bool reverse, bool plateau = false)
        {
            const int n = 256;
            var tex = new Texture2D(vertical ? 1 : n, vertical ? n : 1, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp };
            var values = new Color32[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / (n - 1);
                if (reverse != vertical) t = 1 - t;
                if (plateau) t = Mathf.Clamp01((t - 0.16f) / 0.84f);
                values[i] = C(0xffffff, (byte)(255 * Mathf.SmoothStep(1,0,t)));
            }
            tex.SetPixels32(values);
            tex.Apply(false, true);
            return tex;
        }

        public void Resize()
        {
            Scale = Mathf.Max(0.25f, Mathf.Min(Screen.width / 1280f, Screen.height / 800f));
            W = Screen.width / Scale;
            H = Screen.height / Scale;
        }

        public void Begin()
        {
            Resize();
            targets.Clear();
            Alpha = 1;
            GUI.color = Color.white;
            GUI.contentColor = Color.white;
        }

        public void ResetInput()
        {
            targets.Clear();
            selected = Hot = default;
            keyboard = false;
        }

        private ActionKey UnderPointer()
        {
            for (int i = targets.Count - 1; i >= 0; i--)
                if (targets[i].Bounds.Contains(pointer)) return targets[i].Action;
            return default;
        }

        public ActionKey Read(in PlayerInput input)
        {
            var next = new Vector2(input.Pointer.x, Screen.height - input.Pointer.y) / Scale;
            if ((next - pointer).sqrMagnitude > 0.5f || input.Attack) keyboard = false;
            pointer = next;
            if (input.Attack)
            {
                Hot = UnderPointer();
                return Hot;
            }
            int delta = input.Nav;
            if (delta != 0 && targets.Count > 0)
            {
                int index = -1;
                for (int i = 0; i < targets.Count; i++)
                    if (targets[i].Action.Equals(selected)) index = i;
                if (index < 0) index = delta > 0 ? -1 : 0;
                index = (index + delta + targets.Count) % targets.Count;
                selected = targets[index].Action;
                keyboard = true;
            }
            Hot = keyboard ? selected : UnderPointer();
            if (input.Accept && targets.Count > 0)
            {
                if (keyboard)
                    for (int i = 0; i < targets.Count; i++)
                        if (targets[i].Action.Equals(selected)) return selected;
                return targets[0].Action;
            }
            return default;
        }

#if REGAME_QA
        public bool PositionOf(ActionKey key, out Vector2 point)
        {
            foreach (var t in targets)
            {
                if (!t.Action.Equals(key)) continue;
                point = t.Bounds.center * Scale;
                point.y = Screen.height - point.y;
                return true;
            }
            point = default;
            return false;
        }
#endif

        public bool Area(float x, float y, float w, float h, ActionKey action, bool enabled = true)
        {
            if (!enabled || action.Id == ActionId.None) return false;
            targets.Add(new Target(new Rect(x,y,w,h), action));
            return Hot.Equals(action);
        }

        public static Color Fade(Color c, float alpha)
        {
            c.a *= Mathf.Clamp01(alpha);
            return c;
        }

        private Rect RectPx(float x, float y, float w, float h)
        {
            float x0 = Mathf.Round(x * Scale), y0 = Mathf.Round(y * Scale);
            return new Rect(x0, y0, Mathf.Max(1,Mathf.Round((x+w) * Scale) - x0),
                Mathf.Max(1,Mathf.Round((y+h) * Scale) - y0));
        }

        public void Image(float x, float y, float w, float h, Texture texture, Color tint, float radius = 0)
        {
            if (w <= 0 || h <= 0 || tint.a <= 0) return;
            var rect = RectPx(x,y,w,h);
            GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill, true, 0, Fade(tint, Alpha),
                0, Mathf.Min(Mathf.Min(rect.width,rect.height) * 0.5f, radius * Scale));
        }

        public void Fill(float x, float y, float w, float h, Color tint, float radius = 0) =>
            Image(x,y,w,h,Texture2D.whiteTexture,tint,radius);
        public void FromTop(float x, float y, float w, float h, Color tint) => Image(x,y,w,h,top,tint);
        public void FromBottom(float x, float y, float w, float h, Color tint) => Image(x,y,w,h,bottom,tint);
        public void FromLeft(float x, float y, float w, float h, Color tint, bool strong = false) =>
            Image(x,y,w,h,strong ? darken : left,tint);
        public void FromRight(float x, float y, float w, float h, Color tint) => Image(x,y,w,h,right,tint);
        public void Illustration(Icon type, float x, float y, float w, float h) =>
            Image(x,y,w,h,glyphs.Get(type),Color.white,5);

        public void Bearing(float cx, float cy, float yaw)
        {
            var before = GUI.matrix;
            GUIUtility.RotateAroundPivot(yaw,new Vector2(cx,cy)*Scale);
            IconAt(Icon.North,cx,cy,23);
            GUI.matrix = before;
        }

        public void IconAt(Icon type, float cx, float cy, float size, Color tint = default)
        {
            if (type == Icon.None) return;
            Image(cx - size * .5f, cy - size * .5f, size, size, glyphs.Get(type), tint == default ? Color.white : tint);
        }

        private GUIStyle Style(int pixels, TextAnchor anchor, bool bold, FontFace face)
        {
            int key = pixels + (bold ? 1024 : 0) + (int)anchor * 2048 + (int)face * 32768;
            if (styles.TryGetValue(key, out var s)) return s;
            s = new GUIStyle
            {
                alignment = anchor, font = fonts[(int)face], fontSize = pixels, wordWrap = false,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                clipping = TextClipping.Overflow, richText = false
            };
            styles.Add(key, s);
            return s;
        }

        public int Prepared { get; private set; }

        /// <summary>Spread first-use font rasterization over frames. Missing characters still render on demand.</summary>
        public void Prime(string characters, bool english, bool atTitle)
        {
            if (string.IsNullOrEmpty(characters) || Prepared >= characters.Length) return;
            if (english && characters[Prepared] > '~') return;
            var style = Style(Mathf.RoundToInt(18*Scale),TextAnchor.MiddleLeft,false,FontFace.Body);
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long budget = System.Diagnostics.Stopwatch.Frequency/(atTitle ? 200 : 1000);
            // Use individual characters so a slow machine stops after its first expensive glyph.
            do
            {
                char c = characters[Prepared];
                if (english && c > '~') return;
                label.text = c.ToString();
                style.CalcSize(label);
                Prepared++;
            } while (Prepared < characters.Length && System.Diagnostics.Stopwatch.GetTimestamp()-start < budget);
        }

        public float Width(string text, float size, bool bold = false, FontFace face = FontFace.Body)
        {
            label.text = text;
            return Style(Mathf.RoundToInt(size * Scale), TextAnchor.MiddleLeft, bold, face).CalcSize(label).x / Scale;
        }

        public void Text(float x, float y, float w, float h, string text, float size, Color tint,
            TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false, bool shadow = false,
            FontFace face = FontFace.Body, bool wrap = false)
        {
            if (string.IsNullOrEmpty(text) || w <= 0) return;
            var rect = RectPx(x,y,w,h);
            label.text = text;
            int pixels = Mathf.Max(8, Mathf.RoundToInt(size * Scale));
            var s = Style(pixels, anchor, bold, face);
            if (!wrap)
            {
                float length = s.CalcSize(label).x;
                if (length > rect.width + 1)
                    s = Style(Mathf.Max(7, Mathf.FloorToInt(pixels * rect.width / length)), anchor, bold, face);
            }
            s.wordWrap = wrap;
            if (shadow)
            {
                s.normal.textColor = Fade(TextShade,Alpha);
                var lower = rect;
                lower.y += Mathf.Max(1, Mathf.Round(1.6f * Scale));
                s.Draw(lower, label, false, false, false, false);
            }
            // IMGUI converts dynamic font colors once more than texture tints in a linear project.
            s.normal.textColor = Fade(tint,Alpha).gamma;
            s.Draw(rect,label,false,false,false,false);
            s.wordWrap = false;
        }

        public void Left(float x, float y, float w, float h, string text, float size = 18, Color color = default,
            bool bold = false, bool shadow = false) =>
            Text(x,y,w,h,text,size,color == default ? Ivory : color,TextAnchor.MiddleLeft,bold,shadow);

        public void Right(float x, float y, float w, float h, string text, float size = 18, Color color = default,
            bool bold = false, bool shadow = false) =>
            Text(x,y,w,h,text,size,color == default ? Ivory : color,TextAnchor.MiddleRight,bold,shadow);

        public void Mid(float x, float y, float w, float h, string text, float size = 18, Color color = default,
            bool bold = false, bool shadow = false) =>
            Text(x,y,w,h,text,size,color == default ? Ivory : color,TextAnchor.MiddleCenter,bold,shadow);

        public void Para(float x, float y, float w, float h, string text, float size, Color color) =>
            Text(x,y,w,h,text,size,color,TextAnchor.UpperLeft,false,false,FontFace.Body,true);

        public void Border(float x, float y, float w, float h, Color tint, float thickness = 1, float radius = 0)
        {
            GUI.DrawTexture(RectPx(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                Fade(tint, Alpha),Mathf.Max(1,thickness * Scale),radius * Scale);
        }

        public void Line(float x1, float y1, float x2, float y2, Color color, float thickness = 1)
        {
            Matrix4x4 before = GUI.matrix;
            var delta = new Vector2(x2 - x1,y2 - y1);
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x) * Mathf.Rad2Deg, new Vector2(x1,y1) * Scale);
            Fill(x1,y1 - thickness * .5f,delta.magnitude,thickness,color);
            GUI.matrix = before;
        }

        public void Diamond(float x, float y, float r, Color c)
        {
            var before = GUI.matrix;
            GUIUtility.RotateAroundPivot(45, new Vector2(x,y) * Scale);
            Fill(x-r,y-r,r*2,r*2,c);
            GUI.matrix = before;
        }

        public void Rule(float cx, float y, float half, Color c)
        {
            FromRight(cx-half,y,half-10,1,c);
            FromLeft(cx+10,y,half-10,1,c);
            IconAt(Icon.Star,cx,y,16,c);
        }

        public void Sheet(float x, float y, float w, float h)
        {
            Fill(x-6,y+7,w+12,h+8,Fade(Depth,.38f),16);
            Fill(x,y,w,h,Panel,11);
            FromTop(x+2,y+2,w-4,Mathf.Min(h-4,180),C(0x438d90,58));
            Border(x,y,w,h,Edge,1.25f,11);
            Fill(x+20,y,w-40,2,Fade(Pale,.47f));
            for (int side = -1; side <= 1; side += 2)
            {
                float px = x+w/2 + side*(w/2-14);
                Diamond(px,y+14,3,Honey);
                Diamond(px,y+h-14,3,Edge);
            }
        }

        public void Bar(float x, float y, float w, float h, float progress, Color color, Color back = default)
        {
            Fill(x,y,w,h,back == default ? Depth : back,h/2);
            float amount = Mathf.Clamp01(progress) * (w-2);
            if (amount < 1) return;
            Fill(x+1,y+1,amount,h-2,color,h*.5f);
            if (h >= 7) Fill(x+3,y+2,amount-4,1,Fade(Snow,.37f));
        }

        public void Key(float cx, float cy, string text, float width = 28, float height = 26, bool light = false)
        {
            float x = cx - width / 2, y = cy - height / 2;
            Fill(x,y,width,height,light ? Ivory : ShadeColor,5);
            Border(x,y,width,height,light ? Pale : Fade(Ivory,.62f),1,5);
            Mid(x+3,y,width-6,height,text,height * .58f,light ? SlateBlue : Snow,true);
        }

        public void Button(float x, float y, float w, float h, string text, ActionKey key, bool main = false,
            Icon icon = Icon.None, bool enabled = true, bool danger = false)
        {
            bool hot = Area(x,y,w,h,key,enabled);
            Color fill = !enabled ? Glass : danger ? (hot ? C(0xb3483c) : C(0x683945)) :
                main ? (hot ? Pale : Honey) : (hot ? Hover : Glass);
            Color accent = !enabled ? Faint : main && !danger ? SlateBlue : (hot ? Ivory : Pearl);
            Fill(x,y+3,w,h,Fade(Depth,enabled ? .50f : 0),7);
            Fill(x,y,w,h,fill,7);
            Border(x,y,w,h,!enabled ? Divider : hot ? Pale : main ? Edge : Fade(Pearl,.32f),1,7);
            if (hot && main) Border(x-3,y-3,w+6,h+6,Edge,1,9);
            float offset = icon == Icon.None ? 0 : h * .66f;
            if (offset > 0) IconAt(icon,x+offset*.67f,y+h*.5f,h*.55f,
                (icon <= Icon.Eclipse || icon == Icon.Clock) && enabled ? Color.white : accent);
            Mid(x+8+offset,y,w-16-offset,h,text,h < 40 ? 16 : 19,accent,main || hot);
        }

        public void Dispose()
        {
            glyphs.Dispose();
            foreach (var f in fonts) if (f) UnityEngine.Object.Destroy(f);
            foreach (var t in new[] { left,right,top,bottom,darken }) UnityEngine.Object.Destroy(t);
        }
    }
}

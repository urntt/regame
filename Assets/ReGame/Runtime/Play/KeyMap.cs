using UnityEngine.InputSystem;

namespace ReGame
{
    // The ordinal is the slot in the saved keyboard preference. Keep shared controls together across pages.
    internal enum Bind
    {
        Forward, Left, Back, Right, Use, Food, Dodge, View, Inventory, Map, Atlas,
        Journey, Chimes, Track, Build, Tools, Assist, Style, Rotate, Remove, Album, Technique, Count
    }

    /// <summary>Immutable layout of physical letter positions. Invalid preferences revert as one unit.</summary>
    internal sealed class KeyMap
    {
        public static readonly KeyMap Standard = new KeyMap("WASDEQCVIMNJKTBGHFRXPZ");
        private readonly string[] caps = new string[(int)Bind.Count];
        public string Letters { get; }
        public string Move { get; }
        public string Label(Bind key) => caps[(int)key];
        public Key this[Bind key] => (Key)((int)Key.A+Letters[(int)key]-'A');
        public static bool Allowed(Key key) => key >= Key.A && key <= Key.Z;

        private KeyMap(string value)
        {
            Letters = value;
            Move = value.Substring(0,4);
            for (int i = 0; i < caps.Length; i++) caps[i] = value[i].ToString();
        }

        public static KeyMap Restore(string letters)
        {
            if (letters == null || letters.Length != (int)Bind.Count || letters == Standard.Letters) return Standard;
            for (int i = 0; i < letters.Length; i++)
            {
                char c = letters[i];
                if (c < 'A' || c > 'Z' || letters.IndexOf(c) != i) return Standard;
            }
            return new KeyMap(letters);
        }

        public Bind Owner(Key key)
        {
            if (!Allowed(key)) return Bind.Count;
            int i = Letters.IndexOf((char)('A'+(int)key-(int)Key.A));
            return i < 0 ? Bind.Count : (Bind)i;
        }

        /// <summary>Return a copy with one new binding. Any previous owner receives the displaced key.</summary>
        public KeyMap With(Bind target, Key letter)
        {
            if ((uint)target >= (uint)Bind.Count || !Allowed(letter) || this[target] == letter) return this;
            var other = Owner(letter);
            var next = Letters.ToCharArray();
            if (other != Bind.Count) next[(int)other] = next[(int)target];
            next[(int)target] = (char)('A'+(int)letter-(int)Key.A);
            return Restore(new string(next));
        }
    }
}

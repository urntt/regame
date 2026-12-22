using UnityEngine;
using UnityEngine.InputSystem;

namespace ReGame
{
    /// <summary>Discard the pointer warp on relock and only the holds carried across the screen change.</summary>
    internal struct ResumeInput
    {
        private bool relock, mouse, action, salvage;

        public void Arm(bool recenter = true)
        {
            relock = recenter;
            mouse = action = salvage = true;
        }

        public void Filter(ref PlayerInput input)
        {
            if (relock) input.Look = default;
            relock = false;
            mouse &= input.Held && !input.Attack;
            action &= input.HeldAction && !input.Action;
            salvage &= input.HeldSalvage && !input.Salvage;
            if (salvage) input.HeldSalvage = false;
            if (mouse) input.Held = false;
            if (action) input.HeldAction = false;
        }
    }

    internal struct PlayerInput
    {
        public Vector2 Move, Look, Pointer;
        public bool Jump, Run, Dodge, ChangeView, Action, Attack, Held, Skill, Cancel, Bag, Map, Build;
        public bool UseFood, Rotate, Salvage, Guide, Accept, Inspect, HeldAction, HeldSalvage, Track, Chimes;
        public bool BuildPage, Palette, Blueprint;
        public bool Photo, Album, Hide, Hangar, LocalMap, Technique;
        public int Lift;
        public int Slot, Scroll, Nav;
        public Key Letter;
        public bool UnsupportedKey;

        public static PlayerInput Read(KeyMap layout = null, bool listen = false)
        {
            PlayerInput frame = default;
            if (Mouse.current != null) frame.ReadPointer(Mouse.current);
            if (Keyboard.current != null) frame.ReadKeys(Keyboard.current,layout ?? KeyMap.Standard,listen);
            return frame;
        }

        private void ReadPointer(Mouse mouse)
        {
            Look = mouse.delta.ReadValue();
            Pointer = mouse.position.ReadValue();
            Attack = mouse.leftButton.wasPressedThisFrame;
            Held = mouse.leftButton.isPressed;
            Skill = mouse.rightButton.wasPressedThisFrame;
            float wheel = mouse.scroll.y.ReadValue();
            Scroll = wheel == 0 ? 0 : (int)Mathf.Sign(wheel);
        }

        private void ReadKeys(Keyboard k, KeyMap layout, bool listen)
        {
            if (listen)
            {
                foreach (var key in k.allKeys)
                {
                    if (!key.wasPressedThisFrame) continue;
                    if (KeyMap.Allowed(key.keyCode)) { Letter = key.keyCode; break; }
                    if (key.keyCode != Key.Escape) UnsupportedKey = true;
                }
                Cancel = k.escapeKey.wasPressedThisFrame;
                return;
            }
            bool Hit(Key key) => k[key].wasPressedThisFrame;
            float Axis(Key negative, Key positive) =>
                (k[positive].isPressed ? 1 : 0) - (k[negative].isPressed ? 1 : 0);
            Move = Vector2.ClampMagnitude(new Vector2(Axis(layout[Bind.Left],layout[Bind.Right]),Axis(layout[Bind.Back],layout[Bind.Forward])),1);
            Nav = Hit(Key.UpArrow) || Hit(Key.LeftArrow) ? -1 : Hit(Key.DownArrow) || Hit(Key.RightArrow) ? 1 : 0;
            Accept = Hit(Key.Enter) || Hit(Key.NumpadEnter) || Hit(Key.Space);
            Jump = Hit(Key.Space);
            Run = k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
            Dodge = Hit(Key.LeftCtrl) || Hit(layout[Bind.Dodge]);
            ChangeView = Hit(layout[Bind.View]) || Hit(Key.F5);
            Action = Hit(layout[Bind.Use]);
            HeldAction = k[layout[Bind.Use]].isPressed;
            Cancel = Hit(Key.Escape);
            Bag = Hit(Key.Tab) || Hit(layout[Bind.Inventory]);
            Map = Hit(layout[Bind.Map]);
            LocalMap = Hit(layout[Bind.Atlas]);
            Build = Hit(layout[Bind.Build]);
            UseFood = Hit(layout[Bind.Food]);
            Rotate = Hit(layout[Bind.Rotate]);
            Salvage = Hit(layout[Bind.Remove]);
            HeldSalvage = k[layout[Bind.Remove]].isPressed;
            Guide = Hit(Key.F1);
            Photo = Hit(Key.F2);
            Album = Hit(layout[Bind.Album]);
            Hide = Hit(layout[Bind.Assist]);
            Blueprint = Hit(layout[Bind.Assist]);
            Lift = (int)Axis(layout[Bind.Food],layout[Bind.Use]);
            Inspect = Hit(layout[Bind.Journey]);
            Track = Hit(layout[Bind.Track]);
            Chimes = Hit(layout[Bind.Chimes]);
            BuildPage = Hit(layout[Bind.Tools]);
            Palette = Hit(layout[Bind.Style]);
            Hangar = Hit(layout[Bind.Style]);
            Technique = Hit(layout[Bind.Technique]);
            for (int i = 0; i < 9; i++)
                if (Hit((Key)((int)Key.Digit1+i)) || Hit((Key)((int)Key.Numpad1+i))) Slot = i+1;
        }
    }
}

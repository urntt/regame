using UnityEngine;
using UnityEngine.InputSystem;

namespace ReGame
{
    /// <summary>Discard the pointer warp on relock and only the holds carried across the screen change.</summary>
    internal struct ResumeInput
    {
        private bool relock, mouse, action;

        public void Arm(bool recenter = true)
        {
            relock = recenter;
            mouse = action = true;
        }

        public void Filter(ref PlayerInput input)
        {
            if (relock) input.Look = default;
            relock = false;
            mouse &= input.Held && !input.Attack;
            action &= input.HeldAction && !input.Action;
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

        public static PlayerInput Read()
        {
            PlayerInput frame = default;
            if (Mouse.current != null) frame.ReadPointer(Mouse.current);
            if (Keyboard.current != null) frame.ReadKeys(Keyboard.current);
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

        private void ReadKeys(Keyboard k)
        {
            bool Hit(Key key) => k[key].wasPressedThisFrame;
            float Axis(Key negative, Key positive) =>
                (k[positive].isPressed ? 1 : 0) - (k[negative].isPressed ? 1 : 0);
            Move = Vector2.ClampMagnitude(new Vector2(Axis(Key.A,Key.D),Axis(Key.S,Key.W)),1);
            Nav = Hit(Key.UpArrow) || Hit(Key.LeftArrow) ? -1 : Hit(Key.DownArrow) || Hit(Key.RightArrow) ? 1 : 0;
            Accept = Hit(Key.Enter) || Hit(Key.NumpadEnter) || Hit(Key.Space);
            Jump = Hit(Key.Space);
            Run = k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
            Dodge = Hit(Key.LeftCtrl) || Hit(Key.C);
            ChangeView = Hit(Key.V) || Hit(Key.F5);
            Action = Hit(Key.E);
            HeldAction = k.eKey.isPressed;
            Cancel = Hit(Key.Escape);
            Bag = Hit(Key.Tab) || Hit(Key.I);
            Map = Hit(Key.M);
            LocalMap = Hit(Key.N);
            Build = Hit(Key.B);
            UseFood = Hit(Key.Q);
            Rotate = Hit(Key.R);
            Salvage = Hit(Key.X);
            HeldSalvage = k.xKey.isPressed;
            Guide = Hit(Key.F1);
            Photo = Hit(Key.F2);
            Album = Hit(Key.P);
            Hide = Hit(Key.H);
            Blueprint = Hit(Key.H);
            Lift = (int)Axis(Key.Q,Key.E);
            Inspect = Hit(Key.J);
            Track = Hit(Key.T);
            Chimes = Hit(Key.K);
            BuildPage = Hit(Key.G);
            Palette = Hit(Key.F);
            Hangar = Hit(Key.F);
            Technique = Hit(Key.Z);
            for (int i = 0; i < 9; i++)
                if (Hit((Key)((int)Key.Digit1+i)) || Hit((Key)((int)Key.Numpad1+i))) Slot = i+1;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace ReGame
{
    internal struct PlayerInput
    {
        public Vector2 Move, Look;
        public bool Jump, Run, Dodge, ChangeView, Action, Attack, Held, Skill, Cancel, Bag, Map, Build;
        public bool UseFood, Rotate, Salvage, Guide;
        public int Slot, Scroll;

        public static PlayerInput Read()
        {
            var k = Keyboard.current;
            var mouse = Mouse.current;
            if (k == null || mouse == null) return default;
            bool Hit(Key key) => k[key].wasPressedThisFrame;
            float Axis(Key negative, Key positive) =>
                (k[positive].isPressed ? 1 : 0) - (k[negative].isPressed ? 1 : 0);
            var input = new PlayerInput
            {
                Move = Vector2.ClampMagnitude(new Vector2(Axis(Key.A, Key.D), Axis(Key.S, Key.W)), 1),
                Look = mouse.delta.ReadValue(),
                Jump = Hit(Key.Space), Run = k.leftShiftKey.isPressed, Dodge = Hit(Key.LeftCtrl) || Hit(Key.C),
                ChangeView = Hit(Key.V) || Hit(Key.F5), Action = Hit(Key.E), Cancel = Hit(Key.Escape),
                Attack = mouse.leftButton.wasPressedThisFrame, Held = mouse.leftButton.isPressed,
                Skill = mouse.rightButton.wasPressedThisFrame, Bag = Hit(Key.Tab) || Hit(Key.I),
                Map = Hit(Key.M), Build = Hit(Key.B), UseFood = Hit(Key.Q), Rotate = Hit(Key.R),
                Salvage = Hit(Key.X), Guide = Hit(Key.F1),
                Scroll = (int)Mathf.Sign(mouse.scroll.y.ReadValue())
            };
            if (mouse.scroll.y.ReadValue() == 0) input.Scroll = 0;
            for (int i = 0; i < 9; i++)
                if (Hit((Key)((int)Key.Digit1 + i))) input.Slot = i + 1;
            return input;
        }
    }
}

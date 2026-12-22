using UnityEngine.InputSystem;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Bind changeKey = Bind.Count;
        private Key swapKey;
        private bool confirmLayout, rejectedLetter;

        private bool Listening => page == Page.Controls && changeKey != Bind.Count && swapKey == Key.None;
        private bool PendingBinding => changeKey != Bind.Count || confirmLayout;

        private void CancelBinding()
        {
            changeKey = Bind.Count;
            swapKey = Key.None;
            confirmLayout = rejectedLetter = false;
            ui.ResetInput();
        }

        private void CloseBindings()
        {
            if (PendingBinding) CancelBinding();
            else Go(Page.Options);
        }

        private void BindingInput(PlayerInput input)
        {
            if (input.Cancel || input.Skill) { CloseBindings(); return; }
            if (Listening && input.Letter != Key.None && KeyMap.Allowed(input.Letter))
            {
                var owner = prefs.Keyboard.Owner(input.Letter);
                if (owner == changeKey) CancelBinding();
                else if (owner == Bind.Count) ApplyBindings(prefs.Keyboard.With(changeKey,input.Letter));
                else
                {
                    swapKey = input.Letter;
                    ui.ResetInput();
                    sounds.Sound(Cue.Toggle);
                }
                return;
            }
            if (Listening && input.UnsupportedKey)
            {
                rejectedLetter = true;
                sounds.Sound(Cue.Denied,.71f);
                return;
            }
            var action = ui.Read(input);
            if (action.Id == ActionId.None) return;
            sounds.Sound(Cue.Tap,.72f);
            if (PendingBinding)
            {
                if (action.Id == ActionId.SwapKeys && swapKey != Key.None)
                    ApplyBindings(prefs.Keyboard.With(changeKey,swapKey));
                else if (action.Id == ActionId.ConfirmKeys && confirmLayout) ApplyBindings(KeyMap.Standard);
                else if (action.Id == ActionId.CancelBinding) CancelBinding();
                return;
            }
            switch (action.Id)
            {
                case ActionId.CaptureKey:
                    changeKey = (Bind)action.Value;
                    ui.ResetInput();
                    break;
                case ActionId.ResetKeys:
                    confirmLayout = true;
                    ui.ResetInput();
                    break;
                case ActionId.Back:
                    CloseBindings();
                    break;
            }
        }

        private void ApplyBindings(KeyMap next)
        {
            prefs.SetLayout(next);
            CancelBinding();
            sounds.Sound(Cue.Upgrade,.52f,0,1.2f);
            Notify(T("键位已保存","Controls saved"),Sea,1.34f);
        }
    }
}

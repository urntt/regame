#if REGAME_QA
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator ControlsReview()
        {
            static ActionKey Assign(Bind id) => new ActionKey(ActionId.CaptureKey,(int)id);
            void Type(Key key) => Simulate(new PlayerInput { Letter = key });

            Require(prefs.Keyboard == KeyMap.Standard && page == Page.Title,"start with isolated preferences");
            yield return Click(ActionId.Options);
            yield return Click(ActionId.Controls);
            yield return Snap("standard");
            Require(page == Page.Controls && !ui.PositionOf(ActionId.ResetKeys,out _),"standard layout has no changes to undo");
            yield return Click(Assign(Bind.Forward));
            yield return Snap("assign");
            Simulate(new PlayerInput { UnsupportedKey = true });
            yield return Snap("rejected");
            Require(Listening && rejectedLetter && MoveKeys == "WASD","reserved controls are not assignable");
            Simulate(new PlayerInput { Cancel = true });
            Require(page == Page.Controls && !PendingBinding,"escape cancels capture");
            yield return Click(Assign(Bind.Use));
            Type(Key.Q);
            yield return Snap("swap");
            Require(!Listening && PendingBinding && Hot(Bind.Use) == "E","preview before swapping");
            yield return Click(ActionId.CancelBinding);
            Require(prefs.Keyboard == KeyMap.Standard,"cancel swap preserves layout");
            yield return Click(Assign(Bind.Use));
            Type(Key.Q);
            yield return Click(ActionId.SwapKeys);
            Require(Hot(Bind.Use) == "Q" && Hot(Bind.Food) == "E","swap applies together");
            yield return Click(Assign(Bind.Back));
            PauseForFocusLoss();
            Require(!PendingBinding && Hot(Bind.Back) == "S","lose focus during capture");
            yield return Click(Assign(Bind.Forward));
            Type(Key.I);
            yield return Click(ActionId.SwapKeys);
            yield return Click(Assign(Bind.Build));
            Type(Key.U);
            Require(Hot(Bind.Build) == "U" && MoveKeys == "IASD" && Hot(Bind.Inventory) == "W","swap and use a free letter");
            yield return Click(Assign(Bind.Tools));
            Type(Key.L);
            yield return Click(Assign(Bind.Dodge));
            Type(Key.O);
            yield return Click(Assign(Bind.Atlas));
            Type(Key.M);
            yield return Click(ActionId.SwapKeys);
            yield return Snap("changed");
            yield return Click(ActionId.Back);
            Require(page == Page.Options,"return to options from controls");
            yield return Click(new ActionKey(ActionId.Language,1));
            yield return Click(ActionId.Controls);
            yield return Snap("changed-en");
            yield return Click(Assign(Bind.Assist));
            Type(Key.U);
            yield return Snap("preview-en");
            PauseForFocusLoss();
            Require(!PendingBinding && Hot(Bind.Assist) == "H","loss of focus cancels pending swap");
            yield return Click(ActionId.Back);
            yield return Click(ActionId.Back);
            Require(page == Page.Title && prefs.Keyboard != KeyMap.Standard,"return to title");
            yield return Click(ActionId.Begin);
            Ticks(81);
            yield return Snap("first-steps");
            Require(NeedsFirstSteps && MoveKeys == "IASD","first steps show the new layout");
            Simulate(new PlayerInput { Guide = true });
            yield return Snap("manual-en");
            Simulate(new PlayerInput { Guide = true });
            Simulate(new PlayerInput { Build = true });
            Ticks(3);
            Require(building,"open building with updated action");
            yield return Snap("tools-en");
            Simulate(new PlayerInput { Cancel = true });
            Simulate(new PlayerInput { Cancel = true });
            yield return Click(ActionId.Options);
            yield return Click(new ActionKey(ActionId.Language,-1));
            yield return Click(ActionId.Back);
            Require(page == Page.Pause && !En,"settings preserve the pause menu");
            yield return Click(ActionId.Resume);
            Simulate(new PlayerInput { Guide = true });
            yield return Snap("manual");
            Back();
            Simulate(new PlayerInput { Photo = true });
            yield return Snap("album-keys");
            Simulate(new PlayerInput { Photo = true });
            Simulate(new PlayerInput { LocalMap = true });
            Ticks(8);
            yield return Snap("atlas-keys");
            Back();
            Back();
            int revision = game.Revision;
            yield return Click(ActionId.Options);
            yield return Click(ActionId.Controls);
            yield return Click(ActionId.ResetKeys);
            yield return Snap("reset");
            yield return Click(ActionId.CancelBinding);
            Require(MoveKeys == "IASD","cancel a reset");
            yield return Click(ActionId.ResetKeys);
            yield return Click(ActionId.ConfirmKeys);
            Require(prefs.Keyboard == KeyMap.Standard && Hot(Bind.Build) == "B" && !En,"restore only letter keys");
            Back();
            Back();
            Require(page == Page.Pause && game.Revision == revision,"change controls without editing the island");
            yield return Click(ActionId.Resume);
        }
    }
}
#endif

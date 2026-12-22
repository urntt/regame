#if REGAME_QA
using System.Collections;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator SettingsReview()
        {
            void Drag(ActionId id, float at, bool first = true)
            {
                var track = SliderArea(id);
                float x = (track.x+at*track.width)*ui.Scale;
                float y = Screen.height-track.center.y*ui.Scale;
                Simulate(new PlayerInput { Pointer = new Vector2(x,y), Held = true, Attack = first });
            }
            ActionKey Next(ActionId id) => new ActionKey(id,1);
            yield return Click(ActionId.Options);
            yield return Snap("default");
            Drag(ActionId.Music,.2f);
            Require(prefs.Music == 2 && draggingOption == ActionId.Music,"click on slider");
            Drag(ActionId.Volume,1.3f,false);
            Require(prefs.Volume == 7 && prefs.Music == 10,"drag maintains original slider past the end");
            Drag(ActionId.Volume,-.2f,false);
            Require(prefs.Music == 0,"lower bound");
            PauseForFocusLoss();
            Drag(ActionId.Volume,.8f,false);
            Require(prefs.Music == 0 && draggingOption == ActionId.None,"focus loss releases slider");
            Drag(ActionId.Motion,0);
            Drag(ActionId.ViewAngle,1);
            Drag(ActionId.Sensitivity,.56f);
            Simulate(default);
            Require(hero.Motion == 0 && hero.FieldOfView == 92 && prefs.Look == 7,"apply camera sliders");
            yield return Click(Next(ActionId.Pacing));
            prefs.ApplyPacing();
            Require(Application.targetFrameRate == 144 && QualitySettings.vSyncCount == 0,"frame cap");
            for (int i = 0; i < 3; i++) yield return Click(Next(ActionId.Pacing));
            prefs.ApplyPacing();
            Require(prefs.FrameCap == 0 && Application.targetFrameRate == -1 && QualitySettings.vSyncCount == 1,
                "display sync replaces the frame cap");
            yield return Click(Next(ActionId.Shoulder));
            yield return Click(Next(ActionId.Invert));
            yield return Click(Next(ActionId.Reticle));
            yield return Click(Next(ActionId.Numbers));
            Require(hero.LeftShoulder && prefs.InvertY && !prefs.Numbers && prefs.Reticle == 1,"change aiming preferences");
            yield return Snap("ring");
            yield return Click(Next(ActionId.Pacing));
            yield return Click(Next(ActionId.Pacing));
            prefs.ApplyPacing();
            Require(Application.targetFrameRate == 60 && QualitySettings.vSyncCount == 0,"return to review timing");
            yield return Click(Next(ActionId.Language));
            yield return Click(Next(ActionId.Reticle));
            yield return Snap("settings-en");
            yield return Click(ActionId.Back);
            yield return Click(ActionId.Begin);
            Ticks(8);
            Require(page == Page.Play && eyes.fieldOfView == 92,"applied field of view");
            float pitch = hero.Pitch;
            Simulate(new PlayerInput { Look = new Vector2(0,45), ChangeView = true });
            Ticks(40);
            Require(hero.Third && eyes.transform.position.x < -.46f && hero.Pitch > pitch+3,"left shoulder and inverted Y");
            yield return Snap("left");
            Simulate(new PlayerInput { Photo = true });
            Ticks(3);
            float height = eyes.transform.forward.y;
            Simulate(new PlayerInput { Look = new Vector2(0,50) });
            Require(eyes.transform.forward.y < height-.05f,"invert photo camera");
            Simulate(new PlayerInput { Photo = true });
            Back();
            yield return Click(ActionId.Options);
            Go(Page.Quit);
            yield return Click(ActionId.Back);
            Require(page == Page.Options,"cancel quit inside settings");
            yield return Click(new ActionKey(ActionId.Shoulder,-1));
            yield return Click(new ActionKey(ActionId.Reticle,-1));
            yield return Click(new ActionKey(ActionId.Invert,-1));
            Drag(ActionId.ViewAngle,.36f);
            yield return Click(ActionId.Back);
            Require(page == Page.Pause,"preserve pause as settings origin after canceled quit");
            yield return Click(ActionId.Resume);
            Ticks(5);
            Simulate(new PlayerInput { Look = new Vector2(0,45) });
            Require(eyes.transform.position.x > .46f && Mathf.Abs(hero.Pitch-pitch) < .1f,"return to right shoulder and normal Y");
            yield return Snap("right");
        }
    }
}
#endif

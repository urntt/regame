using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private MillGallery gallery;
        private Stamp? nearStamp;
        private Vector3 millPosition;
        private float millYaw, millPitch;
        private bool atMill, millThird, nearExit, hideGallery, turningExhibit;

        private void EnterGallery()
        {
            if (page != Page.Play || !atMill || !level.Mill) return;
            if (waypoint?.Kind == Landmark.Mill) waypoint = null;
            bannerTime = 0;
            fx.Reset();
            millPosition = hero.Position;
            millYaw = hero.Yaw;
            millPitch = hero.Pitch;
            millThird = hero.Third;
            atMill = hideGallery = nearExit = turningExhibit = false;
            nearStamp = null;
            level.Root.gameObject.SetActive(false);
            gallery = new MillGallery(transform,paint,game);
            sky.GalleryLight();
            hero.Warp(MillGallery.Entry,0,-12);
            Go(Page.Gallery);
        }

        private void ReleaseGallery()
        {
            gallery.Release();
            gallery = null;
            level.Root.gameObject.SetActive(true);
            IslandLighting();
            level.RefreshLamps();
            hero.Third = millThird;
            hero.Display(true);
            hero.Reposition(millPosition,millYaw,millPitch);
            nearStamp = null;
            nearExit = hideGallery = turningExhibit = false;
        }

        private void InspectExhibit(int index)
        {
            int n = Passport.All.Count;
            hideGallery = turningExhibit = false;
            readingStamp = (Stamp)((index+n)%n);
            gallery.Select(readingStamp);
            Go(Page.Exhibit);
        }

        private void GalleryPose()
        {
            gallery.Animate(worldTime,hero.Motion,page == Page.Exhibit);
            if (page == Page.Exhibit)
                gallery.View(eyes,hideGallery ? 0 : 233/Mathf.Max(ui.W,1240));
            else hero.Pose(0,true);
        }

        private void GalleryInput(PlayerInput input, float dt)
        {
            if (takingPhoto) return;
            if (input.Hide || hideGallery && input.Cancel)
            {
                hideGallery = !hideGallery;
                turningExhibit = false;
                ui.ResetInput();
                return;
            }
            if (input.Cancel || page == Page.Exhibit && (input.Action || input.Skill)) { Back(); return; }
            if (input.Photo) { TakePhoto(); return; }
            if (page == Page.Exhibit)
            {
                if (input.Nav != 0 || input.Scroll != 0)
                {
                    InspectExhibit((int)gallery.Selection+(input.Nav != 0 ? input.Nav : -input.Scroll));
                    sounds.Sound(Cue.Turn);
                    return;
                }
                var action = hideGallery ? default : ui.Read(input);
                if (input.Attack) turningExhibit = action.Id == ActionId.None;
                if (!input.Held) turningExhibit = false;
                float rotation = input.Move.x*dt*119;
                if (turningExhibit) rotation -= Mathf.Clamp(input.Look.x*.41f/ui.Scale,-60,60);
                gallery.Rotate(rotation);
                if (input.Rotate) gallery.Select(gallery.Selection);
                if (!hideGallery) Dispatch(action);
                return;
            }
            if (suppressInput)
            {
                suppressInput = input.Held || input.HeldAction;
                input = default;
            }
            MoveHero(input,dt);
            hero.Pose(dt,true);
            nearExit = gallery.NearExit(hero);
            nearStamp = gallery.Closest(hero);
            if (!input.Action) return;
            if (nearStamp.HasValue) InspectExhibit((int)nearStamp.Value);
            else if (nearExit) Back();
        }
    }
}

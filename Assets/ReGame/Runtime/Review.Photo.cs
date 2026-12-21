#if REGAME_QA
using System;
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator Shutter(string name, bool mouse = false)
        {
            Simulate(mouse ? new PlayerInput { Attack = true } : new PlayerInput { Accept = true });
            Require(takingPhoto,"capture started "+name);
            for (int i = 0; i < 60 && takingPhoto; i++) yield return null;
            Require(!takingPhoto && alertColor == Sea,"photo stored "+name);
            Simulate(new PlayerInput { Album = true });
            Require(showingAlbum && album.Image && album.Region == level.Zone && album.Image.width == Screen.width &&
                album.Image.height == Screen.height,"decoded at screen dimensions "+name);
            if (!album.Image) yield break;
            // Keep a short, stable alias in the review folder for visual comparison with the viewfinder.
            File.Copy(Path.Combine(PhotoDirectory,album.FileName),Path.Combine(reviewFolder,name+".png"),true);
            Simulate(new PlayerInput { Album = true });
            Require(!showingAlbum && !album.Image,"release album texture");
        }

        private IEnumerator PhotoReview()
        {
            hero.Third = false;
            hero.Warp(level.Entry,15,6);
            Ticks(30);
            Vector3 start = hero.Position;
            float yaw = hero.Yaw, time = worldClock, offset = daylightOffset;
            int revision = game.Revision;
            Simulate(new PlayerInput { Photo = true });
            Require(page == Page.Photo && !hero.Third,"take a first person photo");
            Simulate(new PlayerInput { Album = true });
            Require(showingAlbum && album.Count == 0 && !album.Image,"empty photo library");
            yield return Snap("empty");
            Simulate(new PlayerInput { Cancel = true });
            Simulate(new PlayerInput { BuildPage = true,ChangeView = true });
            Ticks(108,new PlayerInput { Lift = 1 });
            Ticks(6,new PlayerInput { Scroll = 1 });
            Require(lens.Grid && !lens.Traveler,"grid and scenery controls");
            yield return Snap("viewfinder");
            yield return Shutter("valley");
            Simulate(new PlayerInput { Track = true });
            Simulate(new PlayerInput { Track = true });
            Require(lens.Light == 1 && !sky.Night,"preview dusk");
            yield return Shutter("golden",true);
            Simulate(new PlayerInput { Track = true });
            yield return Snap("starlight");
            Require(sky.Night && lens.Light == 2,"preview night");
            yield return Shutter("night");
            Simulate(new PlayerInput { Album = true });
            Require(album.Count == 3 && album.Index == 0,"three unique captures");
            yield return Snap("album");
            Simulate(new PlayerInput { Nav = -1 });
            Require(album.Index == 2 && album.Image,"wrap to oldest");
            Simulate(new PlayerInput { Scroll = -1 });
            Require(album.Index == 0,"wrap with wheel");
            Simulate(new PlayerInput { Hide = true });
            yield return Snap("album-hidden");
            Simulate(new PlayerInput { Cancel = true });
            Ticks(121,new PlayerInput { Scroll = 1, Run = true, Lift = 1, Move = Vector2.right });
            Ticks(108,new PlayerInput { Run = true,Lift = 1,Move = Vector2.right });
            Require((eyes.transform.position-hero.Head).magnitude <= PhotoCamera.Range+.01f &&
                lens.Fov == PhotoCamera.MinFov,"camera stays in range and zoom stops");
            Simulate(new PlayerInput { Rotate = true });
            Require(!lens.Grid && lens.Traveler && lens.Light == -1 && lens.Fov == hero.FieldOfView,"reset lens");
            Simulate(new PlayerInput { Photo = true });
            Require(page == Page.Play && hero.Position == start && hero.Yaw == yaw && !hero.Third && !sky.Night &&
                worldClock == time && daylightOffset == offset && game.Revision == revision,"restore gameplay unchanged");
            Ticks(4);
            Back();
            yield return Snap("photo-pause");
            yield return Click(ActionId.Camera);
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("photo-en");
            Simulate(new PlayerInput { Cancel = true });
            Require(page == Page.Pause && lens == null,"return to pause");
            yield return Click(ActionId.Resume);
            Ticks(2);

            // An inaccessible output directory must not alter the save, leave a black HUD or trap the player.
            string folder = PhotoDirectory;
            string blocker = Path.Combine(folder,"not-a-directory.tmp");
            File.WriteAllText(blocker,"isolated photo test");
            reviewPhotos = blocker;
            album = new PhotoAlbum(PhotoDirectory);
            Simulate(new PlayerInput { Photo = true });
            Simulate(new PlayerInput { Accept = true });
            for (int i = 0; i < 60 && takingPhoto; i++) yield return null;
            Require(!takingPhoto && alertColor == Sunset && !profiles.Failed && game.Revision == revision,
                "failed photo preserves the island");
            yield return Snap("photo-error");
            PauseForFocusLoss();
            Require(page == Page.Pause && !takingPhoto && lens == null,"focus loss pauses the game");
            reviewPhotos = folder;
            album = new PhotoAlbum(PhotoDirectory);
            var broken = Path.Combine(folder,"Windrest-20001231-235959-000-Home-"+Guid.NewGuid().ToString("N")+".png");
            File.WriteAllBytes(broken,new byte[] { 1,2,3 });
            File.WriteAllText(Path.Combine(folder,"unrelated.png"),"unrelated");
            yield return Click(ActionId.Camera);
            Simulate(new PlayerInput { Album = true });
            Simulate(new PlayerInput { Nav = -1 });
            Require(album.Count == 4 && !album.Image,"ignore unrelated names and tolerate truncated capture");
            Simulate(new PlayerInput { Nav = 1 });
            Require(album.Image && album.Index == 0,"continue browsing after damage");
            Simulate(new PlayerInput { Photo = true });
            yield return Click(ActionId.Resume);
            Ticks(2);
            Simulate(new PlayerInput { Build = true });
            Require(building,"build before a focus change");
            PauseForFocusLoss();
            Require(page == Page.Pause && !building,"loss of focus exits building and pauses");
            yield return Click(ActionId.Resume);
            Travel(Region.Wilds);
            var moss = encounter.Nearest(level.Entry,Beast.Moss);
            Approach(moss.Center,2.33f,0,true);
            WaitForAttack(moss,.35f);
            float timer = moss.Timer;
            int before = hp;
            Simulate(new PlayerInput { Photo = true });
            Ticks(30,new PlayerInput { Move = new Vector2(-.80f,.6f),Run = true });
            Ticks(25,new PlayerInput { Lift = -1 });
            Vector3 middle = (moss.Center+hero.Head)*.5f-eyes.transform.position;
            var aim = Quaternion.LookRotation(middle).eulerAngles;
            Simulate(new PlayerInput { Look = new Vector2(Mathf.DeltaAngle(hero.Yaw,aim.y),
                Mathf.DeltaAngle(aim.x,hero.Pitch))/(hero.Sensitivity*lens.Fov/82) });
            Ticks(6,new PlayerInput { Scroll = 1 });
            yield return Shutter("ambush");
            Simulate(new PlayerInput { Cancel = true });
            Require(moss.Timer == timer && hp == before && hero.Third,"combat suspended for a portrait");
            Ticks(30);
            Require(hp < before && !moss.Charging,"pending attack resolves after return");
        }
    }
}
#endif

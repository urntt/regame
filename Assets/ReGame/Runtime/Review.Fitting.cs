#if REGAME_QA
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator SavePortrait(string name)
        {
            Simulate(new PlayerInput { Photo = true });
            for (int j = 0; j < 60 && takingPhoto; j++) yield return null;
            CheckRoute(!takingPhoto && page == Page.Fitting,"camera returns to the fitting room");
            album.Scan();
            CheckRoute(album.Image && album.Region == level.Zone,"portrait appears in the travel album");
            File.Copy(Path.Combine(PhotoDirectory,album.FileName),Path.Combine(reviewFolder,name+".png"),true);
            album.Dispose();
            alertTime = 0;
        }

        private IEnumerator FittingReview()
        {
            hero.Third = false;
            Ticks(10);
            var oldPlace = hero.Position;
            int revision = game.Revision;
            OpenJournal(1);
            yield return Snap("equipment");
            yield return Click(ActionId.Fitting);
            yield return Snap("traveler");
            var gallery = fitting.Root;
            yield return Click(new ActionKey(ActionId.TryBlade,3));
            yield return Click(new ActionKey(ActionId.TryCoat,3));
            yield return Click(new ActionKey(ActionId.TryRelic,(int)Relic.Eclipse));
            yield return Snap("locked");
            Require(!ui.PositionOf(ActionId.ApplySet,out _) && hp == 100 && game.Revision == revision,"no ownership in preview");
            yield return SavePortrait("dawn");
            Simulate(new PlayerInput { Attack = true, Held = true, Pointer = new Vector2(Screen.width,Screen.height)/2 });
            for (int i = 0; i < 6; i++) Simulate(new PlayerInput { Held = true, Look = new Vector2(-75*ui.Scale,0) });
            Require(Mathf.Abs(Mathf.DeltaAngle(fitting.Yaw,160)) > 150,"drag to inspect the back");
            yield return Snap("back");
            Ticks(5,new PlayerInput { Scroll = 1 });
            Require(fitting.Zoom > .5f,"zoom into the model");
            Simulate(new PlayerInput { Hide = true });
            yield return Snap("cape");
            Simulate(new PlayerInput { Cancel = true });
            Require(!hideFitting && page == Page.Fitting,"escape restores panels");
            PauseForFocusLoss();
            yield return Click(ActionId.ResetSet);
            Require(fitting.Kit.Equals(game.Worn) && fitting.Zoom == 0,"reset preview without equipping");
            yield return Click(new ActionKey(ActionId.TryBlade,2));
            yield return Click(new ActionKey(ActionId.TryCoat,2));
            yield return Click(new ActionKey(ActionId.TryRelic,(int)Relic.Sparrow));
            yield return SavePortrait("wind");
            yield return Click(ActionId.Pin);
            Require(tracking?.Craft == Recipe.WindCoat,"track the last selected locked item");
            Back();
            yield return null;
            Require(page == Page.Journal && journalTab == 1 && fitting == null && !gallery &&
                game.Revision == revision && hero.Position == oldPlace,"close the room at the original journal tab");
            Back();
            Ticks(12);
            Require(eyes.transform.position.y < 4 && !hero.Third && game.Blade == 0,"restore the first person camera");

            // Equipment and clears are provided here to isolate appearance and ownership tests.
            Supply();
            FacePlot(-2,0);
            Assemble(Piece.Bench,-2,0,2);
            BuildMode(false);
            game.Loot(Beast.Guard,out _,out _,out _);
            for (int i = 0; i < 3; i++)
                game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(i == 2,6300));
            foreach (Recipe id in Rules.Recipes)
                if (id != Recipe.Tonic) CheckRoute(game.Craft(id) == Result.Ok,"craft "+id);
            Require(!tracking.HasValue,"discard a tracked tier acquired outside the workbench UI");
            OutfitChanged();
            life.Restore();
            Wield(Tool.Sword);
            OpenFixture(Piece.Bench);
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.IronBlade));
            yield return Snap("compare");
            yield return Click(ActionId.Fitting);
            Require(fitting.Kit.Blade == 1 && game.Blade == 3,"try the selected recipe before equipping it");
            yield return Click(new ActionKey(ActionId.TryCoat,1));
            yield return Click(new ActionKey(ActionId.TryRelic,(int)Relic.Turtle));
            Dispatch(ActionId.Language);
            yield return Snap("iron-en");
            yield return SavePortrait("iron");
            int health = hp;
            yield return Click(ActionId.ApplySet);
            Require(game.Worn.Equals(fitting.Kit) && hp == health,"wear all three pieces without a free heal");
            life.Restore();
            health = hp;
            yield return Click(new ActionKey(ActionId.TryCoat,0));
            yield return Click(ActionId.TryRelic);
            Require(hp == health && hp > game.Project(fitting.Kit).MaxHealth,"previewing a smaller health pool preserves health");
            yield return Snap("lower");
            yield return Click(ActionId.ApplySet);
            Require(hp == game.MaxHealth && hp < health,"clamp health only on apply");
            yield return Click(new ActionKey(ActionId.TryBlade,3));
            yield return Click(new ActionKey(ActionId.TryCoat,3));
            yield return Click(new ActionKey(ActionId.TryRelic,(int)Relic.Eclipse));
            yield return Click(ActionId.ApplySet);
            Back();
            Require(page == Page.Craft && recipe == Recipe.IronBlade,"return to the original workbench recipe");
            Back();
            hero.Warp(level.Entry);
            Ticks(6);
            yield return Snap("blade");
            Simulate(new PlayerInput { ChangeView = true });
            yield return Snap("armor");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.Worn.Equals(new Loadout(3,3,Relic.Eclipse)),"restore equipped outfit");
            Travel(Region.Vault,true);
            Ticks(100,new PlayerInput { Move = Vector2.up });
            int clock = encounter.Finish.Time;
            Require(clock > 0,"start a timed trial");
            OpenJournal(1);
            yield return Click(ActionId.Fitting);
            Ticks(75,new PlayerInput { Move = Vector2.right });
            Require(encounter.Finish.Time == clock && fitting.Yaw != 160,"turn around without advancing combat");
            Back();
            Back();
            Ticks(4);
            Require(encounter.Finish.Time > clock && level.Eclipse && eyes.transform.position.y < 5,"resume the trial");
            yield return Snap("resumed");
        }
    }
}
#endif

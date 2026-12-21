#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void CheckSolar(Enemy enemy)
        {
            var spell = enemy.Attack;
            Vector3 At(float angle, float r) => enemy.Position+Turn(angle)*enemy.Direction*r;
            if (enemy.Move == Pattern.Corona)
            {
                Require(!enemy.Covers(At(15,spell.Inner-.02f)) && enemy.Covers(At(15,spell.Inner+.02f)) &&
                    enemy.Covers(At(-120,spell.Radius-.02f)) && !enemy.Covers(At(-120,spell.Radius+.02f)),
                    "corona center and outer boundary");
            }
            else
            {
                bool match = !enemy.Covers(At(0,spell.Radius+.02f));
                for (int i = 0; i < spell.Sectors; i++)
                {
                    float center = i*360f/spell.Sectors;
                    match &= enemy.Covers(At(center,9)) && enemy.Covers(At(center-spell.HalfAngle+.04f,9))
                        && !enemy.Covers(At(center+spell.HalfAngle+.04f,9));
                }
                Require(match,"all sunburst danger sectors and gaps");
            }
        }

        private IEnumerator TrialReview()
        {
            rolls = new System.Random(217);
            Travel(Region.Vault,true);
            Require(level.Zone == Region.Home && !game.EclipseOpen,"no premature Eclipse entry");
            Supply();
            game.Loot(Beast.Guard,out _,out _,out _);
            FacePlot(-2,0,4.2f,90);
            Assemble(Piece.Bench,-2,0);
            BuildMode(false);
            foreach (var recipeId in new[] { Recipe.IronBlade,Recipe.IronCoat,Recipe.WindBlade,Recipe.WindCoat })
                Require(game.Craft(recipeId) == Result.Ok,"prepare "+recipeId);
            for (int i = 0; i < 9; i++) game.Gather(Item.Berry);
            for (int i = 0; i < 8; i++) game.Craft(Recipe.Tonic);
            OutfitChanged();
            life.Restore();
            OpenMap();
            var trial = new ActionKey(ActionId.Difficulty,1);
            var vault = new ActionKey(ActionId.Destination,(int)Region.Vault);
            yield return Click(vault);
            yield return Snap("ordinary");
            Require(!ui.PositionOf(trial,out _),"trial unavailable before first victory");
            yield return Click(ActionId.Travel);
            yield return ClearVault(false);
            if (page != Page.Victory) yield break;
            int normal = game.BestTime(false);
            Require(game.EclipseOpen && normal == encounter.Finish.Time && normal > 0,"normal time and unlock");
            yield return Snap("normal-win");
            yield return Click(ActionId.Respawn);
            OpenMap();
            yield return Click(vault);
            Require(!chartEclipse,"chart defaults to normal");
            yield return Click(trial);
            yield return Snap("trial");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("trial-en");
            if (En) Dispatch(new ActionKey(ActionId.Language,0));
            yield return Click(ActionId.Travel);
            Ticks(75);
            Require(level.Eclipse && encounter.Wave == 0 && encounter.Finish.Time == 0,"approach is untimed");
            Ticks(94,new PlayerInput { Move = Vector2.up });
            int elapsed = encounter.Finish.Time;
            Simulate(new PlayerInput { Cancel = true });
            Ticks(120);
            Require(page == Page.Pause && encounter.Finish.Time == elapsed && elapsed > 0,"pause freezes the timer");
            yield return Click(ActionId.Resume);
            for (int i = 0; i < 4200 && page == Page.Play; i++) Simulate(default);
            Require(page == Page.Down && game.Clears(true) == 0 && game.BestTime(true) == 0 &&
                !game.Has(Relic.Eclipse),"failure leaves times and rewards alone");
            if (page != Page.Down) yield break;
            yield return Click(ActionId.Retry);
            Require(level.Eclipse && encounter.Wave == 0 && encounter.Finish.Time == 0,"retry resets time and keeps difficulty");
            yield return ClearVault(true);
            if (page != Page.Victory) yield break;
            int best = game.BestTime(true);
            Require(best > 0 && best == encounter.Finish.Time && game.BestTime(false) == normal &&
                game.Defeated(Beast.Warden) == 2 && game.Has(Relic.Eclipse) && game.Has(Relic.Turtle) &&
                game.Equipped == Relic.Falcon && game.Bag(Item.Heart) == 3,"first Eclipse win awards and times");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("victory-en");
            yield return Click(ActionId.Respawn);
            OpenJournal(1);
            yield return Click(new ActionKey(ActionId.Relic,(int)Relic.Eclipse));
            Require(game.Equipped == Relic.Eclipse,"equip the Eclipse ring");
            yield return Snap("ring");
            Back();
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.Equipped == Relic.Eclipse && game.BestTime(true) == best && game.BestTime(false) == normal &&
                game.Clears(true) == 1 && game.Clears(false) == 1,"restore records and ring");
            OpenMap();
            yield return Click(vault);
            Require(!chartEclipse,"chart defaults back to normal");
            yield return Click(trial);
            yield return Snap("record");
            yield return Click(new ActionKey(ActionId.Difficulty,0));
            yield return Click(ActionId.Travel);
            Require(!level.Eclipse && level.Zone == Region.Vault,"switch back to ordinary mode");
        }
    }
}
#endif

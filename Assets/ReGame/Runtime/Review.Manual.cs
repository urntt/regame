#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator ManualReview()
        {
            var guide = new PlayerInput { Guide = true };
            var use = new PlayerInput { Action = true };
            var held = new PlayerInput { HeldAction = true };
            var click = new PlayerInput { Attack = true, Pointer = new Vector2(Screen.width,Screen.height)*.5f };
            ActionKey Choice(int i) => new ActionKey(ActionId.StudyItem,i);
            ActionKey LessonTab(Lesson type) => new ActionKey(ActionId.GuidePage,(int)type);
            yield return Click(ActionId.Begin);
            Ticks(50);
            int revision = game.Revision;
            Vector3 home = hero.Position;
            float start = worldClock;
            Simulate(guide);
            yield return Snap("keys");
            yield return Click(LessonTab(Lesson.Gathering));
            Ticks(20);
            Require(table.Resource.Kind == Item.Wood && table.Root.GetComponentsInChildren<Collider>().Length == 0,
                "new player samples are nonphysical");
            yield return Snap("wood");
            for (int i = 0; i < StudyTable.Materials.Length; i++)
            {
                yield return Click(Choice(i));
                var sample = table.Resource;
                Require(sample.Kind == StudyTable.Materials[i] && sample.Available,"sample " + sample.Kind);
                if (i > 0) yield return Snap("model-"+sample.Kind);
                if (i == 1) yield return Click(ActionId.StudyAction);
                else Simulate(use);
                Ticks(10,held);
                if (i == 0) yield return Snap("chop");
                Ticks(118,held);
                Require(!sample.Available && game.Bag(sample.Kind) == (sample.Kind == Item.Berry ? 5 : 0),
                    "finish gathering without touching real inventory");
                if (i == 0)
                {
                    yield return Snap("finish");
                    Simulate(click);
                    Require(sample.Available && sample.Remaining < sample.Hits,"repeat practice from model");
                }
            }
            Dispatch(ActionId.Language);
            yield return Click(LessonTab(Lesson.Cabin));
            yield return Snap("floor-en");
            for (int i = 1; i < CabinPlan.Steps; i++)
            {
                Simulate(click);
                Ticks(22);
                Require(table.Index == i && game.Buildings.Count == 0,"view part " + i);
                if (i == CabinPlan.StairIndex) yield return Snap("step-en");
            }
            yield return Click(ActionId.StudyFinish);
            Ticks(29);
            Require(table.Style == Finish.Lagoon,"preview lagoon");
            yield return Snap("house-en");
            yield return Click(LessonTab(Lesson.Workshop));
            yield return Snap("bench-en");
            for (int i = 1; i < StudyTable.Equipment.Length; i++)
            {
                yield return Click(Choice(i));
                Ticks(9);
                Require(table.Index == i && table.Rank == 1,"workshop " + i);
                if (Rules.Helper(StudyTable.Equipment[i]))
                {
                    yield return Click(ActionId.StudyAction);
                    Simulate(use);
                    Require(table.Rank == 3,"preview upgraded helper");
                }
                if (i == 2) yield return Snap("helper-en");
                if (i == 4) yield return Snap("bees-en");
                if (i == 5) yield return Snap("relay-en");
            }
            Simulate(new PlayerInput { Slot = 5 });
            yield return Snap("dodge-en");
            var drill = table.Fight;
            yield return Click(ActionId.StudyAction);
            Ticks(125);
            Require(drill.Phase == DrillPhase.Hit,"drill without input");
            Simulate(use);
            Ticks(75);
            Simulate(new PlayerInput { Dodge = true });
            Ticks(48);
            Require(drill.Phase == DrillPhase.Early,"early practice dodge");
            yield return Snap("early-en");
            Dispatch(ActionId.Language);
            Simulate(use);
            Ticks(93);
            PauseForFocusLoss();
            float charge = drill.Charge;
            Ticks(123);
            Require(drillPaused && charge == drill.Charge && charge > 0,"focus pauses the clock");
            yield return Click(ActionId.StudyAction);
            for (int i = 0; i < 32 && drill.Charge < .82f; i++) Simulate(default);
            yield return Snap("timing");
            Simulate(new PlayerInput { Dodge = true });
            Ticks(10);
            Require(drill.Phase == DrillPhase.Counter,"practice parry");
            yield return Snap("counter");
            Simulate(click);
            Ticks(6);
            Require(drill.Phase == DrillPhase.Success && drill.Counters == 1,"tap to riposte");
            yield return Snap("success");
            var root = table.Root;
            Simulate(guide);
            Require(table == null && game.Revision == revision && game.Buildings.Count == 0 && hero.Position == home &&
                worldClock == start && hp == game.MaxHealth && life.Riposte == 0 && hero.Stamina == 100,
                "practice leaves the character, clock, combat and island intact");
            Ticks(30,new PlayerInput { Held = true });
            yield return null;
            yield return null;
            Require(!root && page == Page.Play && life.AttackDelay == 0,"release stage and swallow carried clicks");
            Back();
            yield return Click(ActionId.Manual);
            yield return Click(LessonTab(Lesson.Workshop));
            yield return Click(Choice(3));
            yield return Snap("workshop");
            yield return Click(ActionId.Back);
            Require(page == Page.Pause,"return to pause");
            yield return Click(ActionId.Resume);
            Supply();
            FacePlot(2,0,4.59f);
            Simulate(new PlayerInput { Blueprint = true });
            Simulate(click);
            Ticks(15);
            Require(fixedPlot && blueprint.Installed == 1,"fix a real plot");
            CabinPlan plot = blueprint.Plan;
            Simulate(guide);
            Require(table.Topic == Lesson.Cabin,"builder shortcut");
            yield return Click(Choice(6));
            Ticks(36);
            yield return Snap("cabin");
            Simulate(guide);
            Ticks(4);
            Require(building && fixedPlot && blueprint.Plan.Equals(plot) && blueprint.Installed == 1,
                "preserve builder and locked site");
            Simulate(click);
            Ticks(14);
            Require(blueprint.Installed == 2 && game.Buildings.Count == 2,"install real door after practice");
            yield return Snap("preserved");
            Simulate(new PlayerInput { Blueprint = true });
            LookAt(level.Find(Piece.Door).Position);
            Ticks(4);
            Require(targeted?.Kind == Piece.Door,"aim at built doorway");
            Simulate(guide);
            Simulate(guide);
            Ticks(48,new PlayerInput { HeldSalvage = true });
            Require(game.Buildings.Count == 2 && salvageProgress == 0,"held key cannot dismantle through field guide");
            Simulate(default);
            Simulate(new PlayerInput { HeldSalvage = true, Salvage = true });
            Ticks(38,new PlayerInput { HeldSalvage = true });
            Require(game.Buildings.Count == 1 && !game.Exists(Piece.Door),"press again to dismantle");
        }
    }
}
#endif

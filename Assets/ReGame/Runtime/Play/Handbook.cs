using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private StudyTable table;
        private bool drillPaused, studyHeld;
        private Lesson ActiveLesson => table?.Topic ?? Lesson.Keys;

        private void OpenManual()
        {
            if (page is not (Page.Pause or Page.Play)) return;
            salvageProgress = 0;
            Go(Page.Manual);
            if (building) TurnGuide(Lesson.Cabin);
        }

        private void ReleaseTable()
        {
            if (table == null) return;
            table.Release();
            table = null;
            hero.Display(true);
            IslandLighting();
            hero.Pose(0,building);
        }

        private void TurnGuide(Lesson topic)
        {
            if (ActiveLesson == topic) return;
            ReleaseTable();
            drillPaused = studyHeld = false;
            sounds.Sound(Cue.Turn,.74f);
            ui.ResetInput();
            if (topic == Lesson.Keys) return;
            table = new StudyTable(topic,transform,paint,eyes,game);
            hero.Display(false);
            sky.StudioLight();
            table.Advance(0,0);
            table.Pose(eyes,ui.H,hero.Motion);
        }

        private void ManualInput(PlayerInput input, float dt)
        {
            if (input.Cancel || input.Skill || input.Guide) { Back(); return; }
            var key = ui.Read(input);
            if (key.Id == ActionId.Back) { Back(); return; }
            if (input.Slot is >= 1 and <= 5) { TurnGuide((Lesson)(input.Slot-1)); return; }
            if (key.Id == ActionId.GuidePage) { TurnGuide((Lesson)key.Value); return; }
            if (table == null) return;
            bool model = Mathf.Abs(ui.Pointer.x-ui.X) < StudyHalfWidth && ui.Pointer.y > 117 && ui.Pointer.y < ui.H-123;
            bool clicked = input.Attack && model && key.Id == ActionId.None;
            bool activate = key.Id == ActionId.StudyAction || input.Action;
            if (input.Attack) studyHeld = clicked || key.Id == ActionId.StudyAction;
            if (!input.Held) studyHeld = false;
            if (key.Id == ActionId.StudyItem || input.Scroll != 0 && table.Choices > 1)
            {
                int index = key.Id == ActionId.StudyItem ? key.Value :
                    (table.Index-input.Scroll+table.Choices)%table.Choices;
                table.Select(index);
                sounds.Sound(table.Topic == Lesson.Cabin ? Cue.Place : Cue.Toggle,.57f);
            }
            if (key.Id == ActionId.StudyFinish || input.Palette && table.Topic is Lesson.Cabin or Lesson.Workshop)
            {
                table.StyleNext();
                sounds.Sound(Cue.Toggle,.7f);
            }
            Cue? feedback = null;
            switch (table.Topic)
            {
                case Lesson.Gathering:
                    feedback = table.Gather(clicked || activate,studyHeld || input.HeldAction);
                    break;
                case Lesson.Cabin:
                    if (clicked || activate)
                    {
                        table.Select((table.Index+1)%table.Choices);
                        feedback = Cue.Place;
                    }
                    break;
                case Lesson.Workshop:
                    if ((clicked || activate) && Rules.Helper(StudyTable.Equipment[table.Index]))
                    {
                        table.Promote();
                        feedback = Cue.Upgrade;
                    }
                    break;
                case Lesson.Combat:
                    if (drillPaused)
                    {
                        if (activate) drillPaused = false;
                        return;
                    }
                    if (table.Fight.CanStart && (clicked || activate))
                    {
                        table.StartDuel();
                        feedback = Cue.Toggle;
                    }
                    else feedback = table.Duel(dt,input.Dodge,clicked || activate || studyHeld);
                    break;
            }
            if (feedback.HasValue) sounds.Sound(feedback.Value,.72f);
            table.Advance(dt,-input.Move.x*dt*94);
            table.Pose(eyes,ui.H,hero.Motion);
        }
    }
}

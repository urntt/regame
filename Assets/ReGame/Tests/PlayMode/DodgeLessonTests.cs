using NUnit.Framework;
using ReGame.Core;

namespace ReGame.Tests
{
    public sealed class DodgeLessonTests
    {
        private const float Frame = 1f/60;

        private static void Charge(DodgeLesson lesson)
        {
            lesson.Start();
            for (int i = 0; i < 100 && lesson.Phase == DrillPhase.Approach; i++)
                lesson.Advance(Frame,false,false);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Charge));
        }

        private static void Attempt(DodgeLesson lesson, float at)
        {
            Charge(lesson);
            bool dodged = false;
            for (int i = 0; i < 100 && lesson.Phase == DrillPhase.Charge; i++)
            {
                bool now = !dodged && lesson.Charge >= at;
                lesson.Advance(Frame,now,false);
                dodged |= now;
            }
        }

        [Test]
        public void DistinguishMistimedDodgeFromNoInput()
        {
            var lesson = new DodgeLesson(new Adventure(1));
            Attempt(lesson,2);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Hit));
            Attempt(lesson,lesson.Window-.08f);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Early));
            Assert.That(lesson.Counters,Is.Zero);
            Assert.That(lesson.CanStart,Is.True);
        }

        [Test]
        public void AParryStillNeedsARealCounterInTime()
        {
            var game = new Adventure(1);
            int revision = game.Revision;
            var lesson = new DodgeLesson(game);
            Attempt(lesson,lesson.Window+.06f);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Counter));
            Assert.That(lesson.Remaining,Is.EqualTo(Combat.RiposteWindow));
            for (int i = 0; i < 121; i++) lesson.Advance(Frame,false,false);
            lesson.Advance(Frame,false,true);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Expired));
            Assert.That(lesson.Damage,Is.Zero);
            Attempt(lesson,.92f);
            lesson.Advance(Frame,false,true);
            Assert.That(lesson.Phase,Is.EqualTo(DrillPhase.Success));
            Assert.That(lesson.Damage,Is.EqualTo(Combat.Damage(game.Stats.Attack,false,1,false,true)));
            for (int i = 0; i < 60; i++) lesson.Advance(Frame,true,true);
            Assert.That(lesson.Counters,Is.EqualTo(1));
            Assert.That(game.Revision,Is.EqualTo(revision));
            Assert.That(game.CurrentGoal,Is.EqualTo(Goal.Gather));
        }

        [Test]
        public void CanPracticeAtDifferentFrameRates()
        {
            foreach (float rate in new[] { 30,60,90,120,144,165,240 })
            {
                var lesson = new DodgeLesson(new Adventure(1));
                lesson.Start();
                for (int i = 0; i < rate*4; i++)
                    lesson.Advance(1/rate,lesson.Charge >= .83f,true);
                Assert.That(lesson.Counters,Is.EqualTo(1),"Hz " + rate);
            }
        }
    }
}

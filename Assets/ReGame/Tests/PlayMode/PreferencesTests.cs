using NUnit.Framework;
using UnityEngine;

namespace ReGame.Tests
{
    public sealed class PreferencesTests
    {
        [Test]
        public void MissingPreferencesKeepNewDefaults()
        {
            var prefs = new Preferences(true,true);
            prefs.Restore("{\"Look\":9,\"Hints\":false,\"Music\":0}");
            Assert.That(prefs.Look,Is.EqualTo(9));
            Assert.That(prefs.Music,Is.Zero);
            Assert.That(prefs.Hints,Is.False);
            Assert.That(prefs.Numbers,Is.True);
            Assert.That(prefs.LeftShoulder || prefs.InvertY,Is.False);
            Assert.That(prefs.FrameCap,Is.EqualTo(Preferences.DefaultCap));
            Assert.That(prefs.Reticle,Is.Zero);
        }

        [Test]
        public void RestoreRejectsInvalidModesAndBoundsValues()
        {
            var prefs = new Preferences(true,false);
            prefs.Restore("{\"Look\":-2,\"Music\":12,\"Volume\":-1,\"Sway\":15,\"Fov\":300,\"Reticle\":99,"+
                "\"FrameCap\":-31,\"English\":false,\"Quality\":5}");
            Assert.That(prefs.Look,Is.EqualTo(1));
            Assert.That(prefs.Music,Is.EqualTo(10));
            Assert.That(prefs.Volume,Is.Zero);
            Assert.That(prefs.Sway,Is.EqualTo(10));
            Assert.That(prefs.Fov,Is.EqualTo(92));
            Assert.That(prefs.Reticle,Is.EqualTo(2));
            Assert.That(prefs.FrameCap,Is.EqualTo(Preferences.DefaultCap));
            Assert.That(prefs.English,Is.True);
            Assert.That(prefs.Quality,Is.EqualTo(2));
        }

        [Test]
        public void CameraAndDisplaySurviveReopening()
        {
            var prefs = new Preferences(true,true);
            foreach (var id in new[] { ActionId.Invert, ActionId.Shoulder, ActionId.Numbers, ActionId.Reticle })
                prefs.Change(new ActionKey(id,-1));
            foreach (int rate in new[] { 144, 165, 240, 0, 30, 60, 90, 120 })
            {
                prefs.Change(new ActionKey(ActionId.Pacing,1));
                var restored = new Preferences(true,true);
                restored.Restore(JsonUtility.ToJson(prefs));
                Assert.That(restored.FrameCap,Is.EqualTo(rate));
                Assert.That(restored.InvertY && restored.LeftShoulder,Is.True);
                Assert.That(restored.Numbers,Is.False);
                Assert.That(restored.Reticle,Is.EqualTo(2));
            }
            prefs.Change(new ActionKey(ActionId.Pacing,-1));
            Assert.That(prefs.FrameCap,Is.EqualTo(90));
        }

        [Test]
        public void DraggingAndSteppingUseTheSameIntervals()
        {
            var prefs = new Preferences(true,true);
            foreach (var id in new[] { ActionId.Music, ActionId.Volume, ActionId.ViewAngle, ActionId.Motion, ActionId.Sensitivity })
            {
                var initial = prefs.Slider(id);
                Assert.That(initial.StepsTo(initial.Fraction),Is.Zero);
                for (int i = -10; i <= 110; i++)
                {
                    float at = i*.01f;
                    int delta = prefs.Slider(id).StepsTo(at);
                    prefs.Change(new ActionKey(id,delta));
                    var value = prefs.Slider(id);
                    Assert.That(value.StepsTo(at),Is.Zero);
                    Assert.That(value.StepsTo(value.Fraction),Is.Zero);
                    Assert.That(value.Fraction,Is.EqualTo(Mathf.Clamp01(at)).Within(.051f));
                }
            }
        }
    }
}

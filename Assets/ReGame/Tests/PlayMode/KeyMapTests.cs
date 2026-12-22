using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ReGame.Tests
{
    public sealed class KeyMapTests
    {
        [Test]
        public void EveryLetterCanMoveToEveryActionWithoutDroppingAnotherAction()
        {
            var initial = KeyMap.Standard;
            Assert.That(initial.Letters.Length,Is.EqualTo((int)Bind.Count));
            for (Bind command = 0; command < Bind.Count; command++)
            for (Key key = Key.A; key <= Key.Z; key++)
            {
                var other = initial.Owner(key);
                var altered = initial.With(command,key);
                Assert.That(altered[command],Is.EqualTo(key));
                Assert.That(altered.Label(command),Is.EqualTo(key.ToString()));
                Assert.That(KeyMap.Restore(altered.Letters).Letters,Is.EqualTo(altered.Letters));
                if (other != Bind.Count) Assert.That(altered[other],Is.EqualTo(initial[command]));
                for (Bind entry = 0; entry < Bind.Count; entry++)
                {
                    Assert.That(altered.Owner(altered[entry]),Is.EqualTo(entry));
                    if (entry != other && entry != command) Assert.That(altered[entry],Is.EqualTo(initial[entry]));
                }
            }
            Assert.That(initial.Move,Is.EqualTo("WASD"));
        }

        [Test]
        public void UnsupportedOrDamagedLayoutsNeverDisableTheKeyboard()
        {
            var standard = KeyMap.Standard;
            Assert.That(standard.With(Bind.Use,Key.Tab),Is.SameAs(standard));
            Assert.That(standard.With(Bind.Use,Key.None),Is.SameAs(standard));
            Assert.That(standard.With(Bind.Count,Key.A),Is.SameAs(standard));
            Assert.That(standard.Owner(Key.Escape),Is.EqualTo(Bind.Count));
            string rest = standard.Letters.Substring(1);
            foreach (var invalid in new[] { null,"",rest,"A"+rest,"w"+rest,"?"+rest,"00"+rest })
                Assert.That(KeyMap.Restore(invalid),Is.SameAs(standard));
        }

        [Test]
        public void TheLayoutRoundTripsWithoutOverwritingOldPreferences()
        {
            var first = new Preferences(true,true);
            first.Restore("{\"Music\":2,\"Sway\":0}");
            Assert.That(first.Keyboard,Is.SameAs(KeyMap.Standard));
            first.SetLayout(first.Keyboard.With(Bind.Forward,Key.I).With(Bind.Remove,Key.O));
            var second = new Preferences(true,true);
            second.Restore(JsonUtility.ToJson(first));
            Assert.That(second.Keyboard.Move,Is.EqualTo("IASD"));
            Assert.That(second.Keyboard[Bind.Inventory],Is.EqualTo(Key.W));
            Assert.That(second.Keyboard[Bind.Remove],Is.EqualTo(Key.O));
            Assert.That(second.Sway,Is.Zero);
            Assert.That(second.Music,Is.EqualTo(2));
            second.Restore("{\"Volume\":3,\"letters\":\"????\"}");
            Assert.That(second.Volume,Is.EqualTo(3));
            Assert.That(second.Keyboard,Is.SameAs(KeyMap.Standard));
        }
    }
}

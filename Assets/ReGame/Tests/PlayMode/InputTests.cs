using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Input = ReGame.PlayerInput;

namespace ReGame.Tests
{
    /// <summary>InputTestFixture swaps in an isolated runtime and restores the original devices after each test.</summary>
    public sealed class InputTests : InputTestFixture
    {
        private Keyboard keys;
        private Mouse pointer;

        public override void Setup()
        {
            base.Setup();
            keys = InputSystem.AddDevice<Keyboard>();
            pointer = InputSystem.AddDevice<Mouse>();
        }

        private Input Frame(MouseState mouse, params Key[] pressed)
        {
            InputSystem.QueueStateEvent(keys,new KeyboardState(pressed));
            InputSystem.QueueStateEvent(pointer,mouse);
            InputSystem.Update();
            return Input.Read();
        }

        [Test]
        public void ReturningFromGuideWaitsForAFreshDismantlePress()
        {
            var gate = new ResumeInput();
            gate.Arm();
            for (int i = 0; i < 50; i++)
            {
                var held = new PlayerInput { HeldSalvage = true };
                gate.Filter(ref held);
                Assert.That(held.HeldSalvage,Is.False);
            }
            var fresh = new PlayerInput { HeldSalvage = true, Salvage = true };
            gate.Filter(ref fresh);
            Assert.That(fresh.HeldSalvage && fresh.Salvage,Is.True);
        }

        [Test]
        public void SimultaneousKeysAndClicksDistinguishEdgesFromHolds()
        {
            var mouse = new MouseState().WithButton(MouseButton.Left).WithButton(MouseButton.Right);
            var start = Frame(mouse,Key.W,Key.D,Key.LeftShift,Key.Space,Key.E,Key.X,Key.C);
            Assert.That(start.Move.magnitude,Is.EqualTo(1).Within(.0001f));
            Assert.That(start.Move.x,Is.EqualTo(start.Move.y).Within(.0001f));
            Assert.That(start.Run && start.Jump && start.Dodge && start.Action && start.Salvage);
            Assert.That(start.Attack && start.Held && start.Skill);
            var held = Frame(mouse,Key.W,Key.D,Key.LeftShift,Key.Space,Key.E,Key.X,Key.C);
            Assert.That(held.Run && held.Held && held.HeldSalvage && held.HeldAction);
            Assert.That(held.Attack || held.Skill || held.Jump || held.Salvage || held.Action || held.Dodge,Is.False);
            var released = Frame(default);
            Assert.That(released.Held || released.HeldSalvage || released.HeldAction || released.Run,Is.False);
            Assert.That(released.Move,Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void ClosingAMenuBlocksCarriedClicksButKeepsFreshKeysAndMovement()
        {
            var input = new ResumeInput();
            var held = new MouseState().WithButton(MouseButton.Left);
            Frame(held,Key.E);
            input.Arm();
            var resume = Frame(held,Key.E,Key.W,Key.Z,Key.V);
            input.Filter(ref resume);
            Assert.That(resume.Move,Is.EqualTo(Vector2.up));
            Assert.That(resume.Technique && resume.ChangeView);
            Assert.That(resume.Held || resume.HeldAction,Is.False);
            var partlyReleased = Frame(held,Key.D);
            input.Filter(ref partlyReleased);
            Assert.That(partlyReleased.Held,Is.False);
            var again = Frame(held,Key.E);
            input.Filter(ref again);
            Assert.That(again.Action && again.HeldAction && !again.Held);
            var released = Frame(default,Key.E);
            input.Filter(ref released);
            var pressed = Frame(held,Key.E);
            input.Filter(ref pressed);
            Assert.That(pressed.Attack && pressed.Held && pressed.HeldAction);
        }

        [Test]
        public void AChangedLayoutDrivesHoldsAxesSharedActionsAndFixedAlternates()
        {
            var map = KeyMap.Standard.With(Bind.Use,Key.Q).With(Bind.Forward,Key.I)
                .With(Bind.Left,Key.J).With(Bind.Dodge,Key.U).With(Bind.Assist,Key.O)
                .With(Bind.Style,Key.L).With(Bind.Technique,Key.F);
            Frame(default,Key.Q,Key.I,Key.J,Key.U,Key.O,Key.L,Key.F);
            var first = Input.Read(map);
            Assert.That(first.Action && first.HeldAction && !first.UseFood && first.Lift == 1);
            Assert.That(first.Move.x,Is.LessThan(-.69f));
            Assert.That(first.Move.y,Is.GreaterThan(.69f));
            Assert.That(first.Dodge && first.Hide && first.Blueprint && first.Hangar && first.Palette && first.Technique);
            Assert.That(first.Inspect || first.Bag,Is.False);
            Frame(default,Key.Q,Key.O,Key.L,Key.F,Key.LeftCtrl,Key.Tab);
            var held = Input.Read(map);
            Assert.That(held.Dodge && held.Bag && held.HeldAction);
            Assert.That(held.Action || held.Hide || held.Blueprint || held.Hangar || held.Technique,Is.False);
            Frame(default,Key.E,Key.A,Key.W);
            var swapped = Input.Read(map);
            Assert.That(swapped.Lift,Is.EqualTo(-1));
            Assert.That(swapped.Inspect && swapped.UseFood && swapped.Bag);
            Assert.That(swapped.Move,Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void OnlyNewLettersAreCapturedAndEscapeAlwaysCancels()
        {
            Frame(default,Key.H);
            var letter = Input.Read(KeyMap.Standard,true);
            Assert.That(letter.Letter,Is.EqualTo(Key.H));
            Assert.That(letter.Hide || letter.Blueprint || letter.UnsupportedKey,Is.False);
            Frame(default,Key.H);
            Assert.That(Input.Read(KeyMap.Standard,true).Letter,Is.EqualTo(Key.None));
            Frame(default,Key.F1);
            var other = Input.Read(KeyMap.Standard,true);
            Assert.That(other.UnsupportedKey && !other.Guide);
            Frame(default,Key.Escape,Key.Space);
            Assert.That(Input.Read(KeyMap.Standard,true).Cancel);
        }

        [Test]
        public void MouseDeltaAndWheelOperateForOneUpdateOnly()
        {
            var position = new Vector2(423,191);
            var delta = new Vector2(7,-16);
            var f = Frame(new MouseState { position = position, delta = delta, scroll = new Vector2(0,-120) });
            Assert.That(f.Scroll,Is.EqualTo(-1));
            Assert.That(f.Look,Is.EqualTo(delta));
            Assert.That(f.Pointer,Is.EqualTo(position));
            InputSystem.Update();
            var next = Input.Read();
            Assert.That(next.Scroll,Is.Zero);
            Assert.That(next.Look,Is.EqualTo(Vector2.zero));
            Assert.That(next.Pointer,Is.EqualTo(position));
            Assert.That(Frame(new MouseState { scroll = new Vector2(0,.05f) }).Scroll,Is.EqualTo(1));
        }

        [Test]
        public void EachNumberSelectsItsMatchingBuildingPart()
        {
            Key[] row = { Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9 };
            for (int i = 0; i < row.Length; i++)
            {
                Assert.That(Frame(default,row[i]).Slot,Is.EqualTo(i+1));
                Assert.That(Frame(default,row[i]).Slot,Is.Zero);
            }
            Assert.That(Frame(default,Key.Digit0).Slot,Is.Zero);
            Assert.That(Frame(default,Key.Numpad1).Slot,Is.EqualTo(1));
            Assert.That(Frame(default,Key.Numpad9).Slot,Is.EqualTo(9));
            Assert.That(Frame(default,Key.Numpad0).Slot,Is.Zero);
        }

        [Test]
        public void MenuNavigationUsesTheSameActionMapAsPlay()
        {
            var first = Frame(default,Key.V,Key.Tab,Key.M,Key.J,Key.F1,Key.B,Key.Q,Key.R,Key.UpArrow,Key.Enter);
            Assert.That(first.ChangeView && first.Bag && first.Map && first.Inspect && first.Guide);
            Assert.That(first.Build && first.UseFood && first.Rotate && first.Accept && first.Nav == -1);
            var next = Frame(default,Key.F5,Key.I,Key.LeftCtrl,Key.Escape,Key.RightArrow,Key.NumpadEnter);
            Assert.That(next.ChangeView && next.Bag && next.Dodge && next.Cancel && next.Nav == 1 && next.Accept);
            var track = Frame(default,Key.RightShift,Key.T,Key.K,Key.G,Key.F);
            Assert.That(track.Run && track.Track && track.Chimes && track.BuildPage && track.Palette && track.Hangar);
            Assert.That(Frame(default,Key.F).Hangar,Is.False);
            Assert.That(Frame(default,Key.N).LocalMap);
            Assert.That(Frame(default,Key.N).LocalMap,Is.False);
        }

        [Test]
        public void PhotoActionsDistinguishHoldingHeightFromSwitchingModes()
        {
            var first = Frame(default,Key.F2,Key.E,Key.H,Key.P);
            Assert.That(first.Photo && first.Hide && first.Blueprint && first.Album && first.Lift == 1);
            var held = Frame(default,Key.F2,Key.E,Key.H,Key.P);
            Assert.That(!held.Photo && !held.Hide && !held.Blueprint && !held.Album && held.Lift == 1);
            Assert.That(Frame(default,Key.E,Key.Q).Lift,Is.Zero);
            Assert.That(Frame(default,Key.Q).Lift,Is.EqualTo(-1));
        }

        [Test]
        public void DisconnectingTheMouseKeepsEscapeAndKeyboardNavigation()
        {
            InputSystem.RemoveDevice(pointer);
            Press(keys.escapeKey);
            Assert.That(Input.Read().Cancel);
            Press(keys.downArrowKey);
            Assert.That(Input.Read().Nav,Is.EqualTo(1));
            Assert.That(Input.Read().Held,Is.False);
        }

        [Test]
        public void DisconnectingTheKeyboardKeepsThePointerUsable()
        {
            InputSystem.RemoveDevice(keys);
            Press(pointer.leftButton);
            var click = Input.Read();
            Assert.That(click.Attack && click.Held);
            Assert.That(click.Move,Is.EqualTo(Vector2.zero));
        }
    }
}

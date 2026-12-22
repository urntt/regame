using NUnit.Framework;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame.Tests
{
    /// <summary>Run real CharacterController and physics queries on an isolated stretch of ground.</summary>
    public sealed class SpaceTests
    {
        private const float Dt = 1f/60;
        private readonly Vector3 origin = new Vector3(-300,120,500);
        private Transform world;
        private Palette paint;
        private Hero hero;
        private Camera eyes;

        [SetUp]
        public void Spawn()
        {
            world = Node(null,"Test ground");
            paint = new Palette();
            Box(world,origin-Y(.25f),V(60,.5f,60));
            eyes = Node(world,"Test eyes").gameObject.AddComponent<Camera>();
            eyes.enabled = false;
            hero = new Hero(world,eyes,paint);
            hero.Warp(origin,0,0);
            Simulate(25);
            Assert.That(hero.Grounded);
        }

        [TearDown]
        public void Clean()
        {
            Shader.SetGlobalInteger("_WindLanternCount",0);
            world.gameObject.SetActive(false);
            Object.Destroy(world.gameObject);
            paint.Dispose();
        }

        private void Simulate(int steps, PlayerInput input = default, float dt = Dt)
        {
            for (int i = 0; i < steps; i++) hero.Step(input,dt);
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void SprintDistanceIsStableAcrossFrameRates(int fps)
        {
            Simulate(fps,new PlayerInput { Move = Vector2.up, Run = true },1f/fps);
            Assert.That(hero.Position.z-origin.z,Is.InRange(6.85f,7.31f));
            Assert.That(hero.Grounded);
        }

        [Test]
        public void AJumpClearsTheDeckAndCannotBeRepeatedMidair()
        {
            hero.Step(new PlayerInput { Jump = true },Dt);
            Assert.That(hero.Jumped);
            Simulate(18);
            Assert.That(hero.Position.y-origin.y,Is.GreaterThan(Cabin.Deck));
            hero.Step(new PlayerInput { Jump = true },Dt);
            Assert.That(hero.Jumped,Is.False);
            Simulate(43);
            Assert.That(hero.Grounded);
            Assert.That(hero.Position.y,Is.EqualTo(origin.y).Within(.061f));
        }

        [Test]
        public void NeutralDodgeRetreatsAndCannotBeSpammed()
        {
            var dash = new PlayerInput { Dodge = true };
            hero.Step(dash,Dt);
            Assert.That(hero.Dodged && hero.Dodging);
            Assert.That(hero.Stamina,Is.EqualTo(75));
            Simulate(17,dash);
            Assert.That(hero.Dodged || hero.Dodging,Is.False);
            Assert.That(hero.Stamina,Is.EqualTo(75));
            Assert.That(hero.Position.z-origin.z,Is.InRange(-4.1f,-3.2f));
            Simulate(68);
            Assert.That(hero.Stamina,Is.EqualTo(100));
            hero.Step(new PlayerInput { Move = Vector2.right, Dodge = true },Dt);
            Assert.That(hero.Position.x,Is.GreaterThan(origin.x));
        }

        [Test]
        public void PhotoCameraSlidesAlongWallsWithoutMovingTheTraveler()
        {
            Vector3 start = hero.Position;
            Box(world,origin+V(0,3,3),V(30,6,.4f));
            Physics.SyncTransforms();
            var camera = new PhotoCamera(hero,eyes);
            var pan = new PlayerInput { Move = Vector2.one.normalized, Run = true };
            for (int i = 0; i < 52; i++) camera.Step(pan,Dt,hero,true);
            camera.Apply(hero,eyes);
            var offset = eyes.transform.position-origin;
            Assert.That(offset.x,Is.GreaterThan(6));
            Assert.That(offset.z,Is.InRange(2.5f,2.74f));
            Assert.That(hero.Position,Is.EqualTo(start));
            camera.Step(new PlayerInput { Rotate = true },Dt,hero,true);
            camera.Apply(hero,eyes);
            Assert.That(Vector3.Distance(eyes.transform.position,hero.Head),Is.LessThan(.04f));
        }

        [Test]
        public void PhotoCameraLimitsZoomAndOnlyPreviewsDaylightAtHome()
        {
            float initial = hero.FieldOfView;
            var camera = new PhotoCamera(hero,eyes);
            camera.Step(new PlayerInput { Track = true },Dt,hero,false);
            Assert.That(camera.Light,Is.EqualTo(-1));
            for (int i = 0; i < 3; i++)
            {
                camera.Step(new PlayerInput { Track = true },Dt,hero,true);
                Assert.That(camera.Light,Is.EqualTo(i));
            }
            for (int i = 0; i < 40; i++) camera.Step(new PlayerInput { Scroll = -1 },Dt,hero,true);
            camera.Apply(hero,eyes);
            Assert.That(eyes.fieldOfView,Is.EqualTo(PhotoCamera.MaxFov));
            Assert.That(hero.FieldOfView,Is.EqualTo(initial));
            hero.Pose(0);
            Assert.That(eyes.fieldOfView,Is.EqualTo(initial));
        }

        [Test]
        public void ThirdPersonCameraPullsInAndReturnsSmoothly()
        {
            hero.Step(new PlayerInput { ChangeView = true },Dt);
            var start = hero.Head;
            float open = Vector3.Distance(eyes.transform.position,start);
            var wall = Box(world,start-Vector3.forward*1.8f,V(4,4,.25f));
            Physics.SyncTransforms();
            hero.Step(default,Dt);
            float close = Vector3.Distance(eyes.transform.position,start);
            Assert.That(close,Is.LessThan(1.71f));
            wall.enabled = false;
            Physics.SyncTransforms();
            hero.Step(default,Dt);
            Assert.That(Vector3.Distance(eyes.transform.position,start),Is.InRange(close,close+.25f));
            Simulate(30);
            Assert.That(Vector3.Distance(eyes.transform.position,start),Is.EqualTo(open).Within(.05f));
            Assert.That(Vector3.Distance(hero.Head,start),Is.LessThan(.02f));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ReticleAcceptsTheResourceButNotAnInterveningWall(bool third)
        {
            hero.Third = third;
            hero.Pose(0);
            var target = Node(world,"Target",origin+V(0,0,2.4f));
            Box(target,Y(1),V(1,2,1));
            Physics.SyncTransforms();
            float Score() => Sight.Score(hero,target.position+Y(1.55f),.56f,1,3.28f,target);
            Assert.That(Score(),Is.LessThan(float.PositiveInfinity));
            var wall = Box(world,origin+V(0,1,1),V(3,3,.1f));
            Physics.SyncTransforms();
            Assert.That(Score(),Is.EqualTo(float.PositiveInfinity));
            wall.enabled = false;
            target.position += Vector3.forward*4;
            Physics.SyncTransforms();
            Assert.That(Score(),Is.EqualTo(float.PositiveInfinity));
        }

        [Test]
        public void GhostsDoNotBlockMovementAndOpenDoorsRemoveOnlyTheCenter()
        {
            var data = new Structure(Piece.Door,1,0,0);
            var ghost = new Building(data,world,paint.Preview,true);
            ghost.SetPose(origin,0);
            Assert.That(ghost.Root.GetComponentsInChildren<Collider>(),Is.Empty);
            var door = new Building(data,world,paint.Surface);
            door.SetPose(origin,0);
            Physics.SyncTransforms();
            bool Blocked(float x) => Physics.Raycast(origin+V(x,1,0),Vector3.forward,2,Hero.SceneryMask);
            Assert.That(Blocked(0) && Blocked(1.21f));
            door.Open(true);
            Physics.SyncTransforms();
            Assert.That(Blocked(0),Is.False);
            Assert.That(Blocked(1.21f));
            Simulate(20,new PlayerInput { Move = Vector2.up });
            Assert.That(door.InDoor(hero));
            Simulate(20,new PlayerInput { Move = Vector2.up });
            Assert.That(door.InDoor(hero),Is.False);
            Assert.That(hero.Position.z,Is.GreaterThan(origin.z+2.4f));
        }

        [Test]
        public void RegrowthWaitsForBothTheTravelerAndBuildingsToMove()
        {
            var model = Node(world,"Timber",origin+V(0,0,3));
            model.gameObject.AddComponent<MeshRenderer>();
            var trunk = Capsule(model,.38f,3);
            var site = new Site(Item.Wood,model);
            Assert.That(site.Strike(site.Hits));
            site.Deplete(14);
            Assert.That(trunk.enabled || site.Available,Is.False);
            site.Animate(1,site.Deadline,site.Base);
            Assert.That(site.Available,Is.False);
            site.Cover(true);
            site.Animate(1,site.Deadline+1,hero.Position);
            Assert.That(site.Available,Is.False);
            site.Cover(false);
            site.Animate(1,site.Deadline+2,hero.Position);
            Assert.That(site.Available && trunk.enabled && model.gameObject.activeSelf);
            Assert.That(site.Remaining,Is.EqualTo(site.Hits));
        }

        [Test]
        public void RevisitingCancelsPartialDamageButKeepsTheHarvestDeadline()
        {
            var model = Node(world,"Timber",origin+V(0,0,3));
            model.localScale = Vector3.one*1.67f;
            var renderer = model.gameObject.AddComponent<MeshRenderer>();
            var trunk = Capsule(model,.38f,3);
            var tree = new Site(Item.Wood,model);
            Assert.That(tree.Strike(1),Is.False);
            tree.Animate(Dt,18,hero.Position);
            tree.Revisit(19);
            Assert.That(tree.Remaining,Is.EqualTo(tree.Hits));
            Assert.That(renderer.HasPropertyBlock(),Is.False);
            Assert.That(model.localRotation,Is.EqualTo(Quaternion.identity));
            tree.Strike(tree.Hits);
            tree.Deplete(20);
            tree.Animate(.16f,20.16f,hero.Position);
            float due = tree.Deadline;
            tree.Revisit(due-.1f);
            Assert.That(tree.Deadline,Is.EqualTo(due));
            Assert.That(tree.Available || trunk.enabled || model.gameObject.activeSelf,Is.False);
            tree.Cover(true);
            tree.Revisit(due);
            Assert.That(tree.Available || model.gameObject.activeSelf,Is.False);
            tree.Cover(false);
            tree.Animate(1,due+1,hero.Position);
            Assert.That(tree.Available && model.gameObject.activeSelf && trunk.enabled);
            Assert.That(model.localScale,Is.EqualTo(Vector3.one*1.67f));
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void BridgeRailStopsAHorizontalDash(int side)
        {
            var level = new Level(world,Region.Home,paint);
            level.Arrive(new Adventure(1),0,false);
            Vector3 above = Island.BridgeHead+Island.BridgeAxis*12+Y(Island.BeaconPoint.y);
            Assert.That(Physics.Raycast(above,Vector3.down,out var hit,above.y,Hero.SceneryMask));
            Vector3 start = hit.point;
            hero.Warp(start,LightStation.Facing.eulerAngles.y,0);
            Simulate(18);
            Assert.That(hero.Grounded);
            hero.Step(new PlayerInput { Dodge = true, Move = Vector2.right*side },Dt);
            Simulate(31);
            float x = side*(Quaternion.Inverse(LightStation.Facing)*(hero.Position-start)).x;
            Assert.That(x,Is.InRange(.9f,1.52f));
            Assert.That(hero.Grounded);
            Assert.That(hero.Position.y,Is.GreaterThan(2));
        }

        [Test]
        public void GalleryStopsDashesAtTheDoorAndBetweenStands()
        {
            var room = new MillGallery(world,paint,new Adventure(1));
            foreach (float angle in new[] { 0f, 24f, 96f, -120f, 180f })
            {
                hero.Warp(default,angle,0);
                Simulate(30);
                Simulate(65,new PlayerInput { Run = true, Move = Vector2.up });
                hero.Step(new PlayerInput { Dodge = true, Move = Vector2.up },Dt);
                Simulate(43,new PlayerInput { Run = true, Move = Vector2.up });
                Assert.That(hero.Grounded);
                Assert.That(hero.Position.Flat().magnitude,Is.InRange(10.55f,11.53f));
            }
            Assert.That(room.NearExit(hero));
            room.Release();
            Assert.That(room.Root.gameObject.activeSelf,Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EachDisplayCanBeSelectedAndKeepsItsCameraClear(bool third)
        {
            var room = new MillGallery(world,paint,new Adventure(1));
            hero.Third = third;
            foreach (var stamp in Passport.All)
            {
                var point = room.Target(stamp);
                var forward = point.Flat().normalized;
                hero.Warp(point.Flat()-forward*2.43f,Quaternion.LookRotation(forward).eulerAngles.y,0);
                Simulate(22);
                hero.Pose(0,true);
                Assert.That(room.Closest(hero),Is.EqualTo(stamp));
                Assert.That(Physics.CheckSphere(eyes.transform.position,.116f,Hero.SceneryMask),Is.False);
                room.Select(stamp);
                room.View(eyes,.17f);
                var uv = eyes.WorldToViewportPoint(point);
                Assert.That(uv.x,Is.InRange(.26f,.4f));
                Assert.That(uv.y,Is.InRange(.29f,.56f));
                Assert.That(uv.z,Is.Positive);
                Assert.That(Physics.CheckSphere(eyes.transform.position,.116f,Hero.SceneryMask),Is.False);
            }
            room.Release();
        }

        [TestCase(false)]
        [TestCase(true)]
        public void BothDoorsAreReachableAndSealsStayClearOfColliders(bool third)
        {
            var level = new Level(world,Region.Tideforge,paint);
            var adventure = new Adventure(1);
            adventure.Loot(Beast.Guard,out _,out _,out _);
            adventure.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,5600));
            adventure.Visit(Region.Tideforge);
            Assert.That(adventure.BeginTide(),Is.EqualTo(Result.Ok));
            level.Arrive(adventure,0,false);
            hero.Third = third;
            foreach (var room in new[] { TideRoom.Sluice,TideRoom.Kiln })
            {
                var point = level.Forge.Target(room);
                var forward = (point-level.Entry).Flat().normalized;
                hero.Warp(point.Flat()-forward*2.6f,Quaternion.LookRotation(forward).eulerAngles.y,0);
                Simulate(25);
                Assert.That(level.Forge.Focus(hero,adventure.Tide),Is.EqualTo(room));
                Assert.That(Physics.CheckSphere(eyes.transform.position,.116f,Hero.SceneryMask),Is.False);
            }
            level.Forge.Enter(TideRoom.Sluice);
            Assert.That(level.Portal.gameObject.activeSelf,Is.False);
            Assert.That(adventure.Tide.Choose(TideRoom.Sluice),Is.EqualTo(Result.Ok));
            for (int i = 0; i < TideRun.Seals; i++)
            {
                hero.Warp(V(TideRun.PlateX(i),0,TideRun.PlateZ(i)));
                Simulate(23);
                Assert.That(hero.Grounded);
                Assert.That(Physics.CheckSphere(hero.Head,.37f,Hero.SceneryMask),Is.False);
                Assert.That(adventure.Tide.Tick(.51f,hero.Position.x,hero.Position.z,hero.Grounded));
                Assert.That(adventure.Tide.Charged(i));
            }
        }

        [Test]
        public void ArenaContainsDashesAcrossRailJoinsInEveryChamber()
        {
            var level = new Level(world,Region.Tideforge,paint);
            hero.Third = true;
            foreach (TideRoom room in System.Enum.GetValues(typeof(TideRoom)))
            {
                level.Forge.Enter(room);
                foreach (float angle in new[] { 0f,5.625f,39.375f,142f,180f,-101f })
                {
                    hero.Warp(Turn(angle)*V(0,0,15.6f),angle);
                    Simulate(22);
                    hero.Step(new PlayerInput { Dodge = true, Move = Vector2.up },Dt);
                    Simulate(40,new PlayerInput { Run = true, Move = Vector2.up });
                    Assert.That(hero.Grounded);
                    Assert.That(hero.Position.Flat().magnitude,Is.InRange(18.06f,18.42f));
                    Assert.That(Physics.CheckSphere(eyes.transform.position,.116f,Hero.SceneryMask),Is.False);
                }
            }
        }

        [Test]
        public void DragonBreathCanPierceActorsButNotSolidGeometry()
        {
            var level = new Level(world,Region.Tideforge,paint);
            level.Forge.Enter(TideRoom.Nest);
            var moss = new Enemy(level,Beast.Moss,0,-5,0);
            var guard = new Enemy(level,Beast.Guard,0,4,0);
            hero.Warp(level.Entry);
            Simulate(25);
            Assert.That(moss.CanHit(hero,true,Technique.DragonBreath));
            Assert.That(guard.CanHit(hero,true,Technique.DragonBreath));
            Assert.That(guard.CanHit(hero,true,Technique.Windburst),Is.False);
            Box(world,Y(1.9f),V(4,4,.45f));
            Physics.SyncTransforms();
            Assert.That(moss.CanHit(hero,true,Technique.DragonBreath));
            Assert.That(guard.CanHit(hero,true,Technique.DragonBreath),Is.False);
        }

        [TestCase(Region.Home)]
        [TestCase(Region.Harbor)]
        [TestCase(Region.Wilds)]
        [TestCase(Region.Vault)]
        [TestCase(Region.Tideforge)]
        public void EntryProvidesSolidGroundAndRoomForBothViews(Region region)
        {
            var level = new Level(world,region,paint);
            level.Step(.1f);
            hero.Warp(level.Entry);
            Simulate(30);
            Assert.That(hero.Grounded);
            Assert.That(Vector3.Distance(level.Entry,hero.Position),Is.LessThan(.17f));
            Assert.That(Physics.CheckSphere(hero.Head,.27f,Hero.SceneryMask),Is.False);
            hero.Step(new PlayerInput { ChangeView = true },Dt);
            Assert.That(Vector3.Distance(hero.Head,eyes.transform.position),Is.GreaterThan(2.5f));
            Assert.That(Physics.CheckSphere(eyes.transform.position,.116f,Hero.SceneryMask),Is.False);
        }
    }
}

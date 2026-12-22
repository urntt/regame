using System.Collections;
using NUnit.Framework;
using ReGame.Core;
using UnityEngine;
using UnityEngine.TestTools;
using static ReGame.Art;

namespace ReGame.Tests
{
    public sealed class ChartTests
    {
        private Transform root;
        private Palette paint;

        [SetUp]
        public void SetUp()
        {
            root = Node(null,"Atlas fixture");
            paint = new Palette();
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(root.gameObject);
            paint.Dispose();
        }

        [TestCase(Region.Home)]
        [TestCase(Region.Harbor)]
        [TestCase(Region.Wilds)]
        [TestCase(Region.Vault)]
        public void LandmarksFitTheSameNorthUpProjectionAsThePlayer(Region region)
        {
            var level = new Level(root,region,paint);
            level.Arrive(new Adventure(500),1,false);
            var grid = new ChartGrid(level);
            void OnMap(Vector3 point)
            {
                var uv = grid.Project(point);
                Assert.That(uv.x,Is.InRange(0,1));
                Assert.That(uv.y,Is.InRange(0,1));
                Assert.That((grid.Ground(uv)-point.Flat()).magnitude,Is.LessThan(.001f));
            }
            OnMap(level.Entry);
            foreach (var marker in ChartPoint.Inspect(level,null))
                OnMap(marker.Target);
            Assert.That(grid.Project(Vector3.forward).y,Is.LessThan(grid.Project(Vector3.zero).y));
            Assert.That(grid.Project(Vector3.right).x,Is.GreaterThan(grid.Project(Vector3.zero).x));
            Assert.That(grid.Locate(Vector2.one,out _),Is.False);
            Assert.That(grid.Locate(grid.Project(level.Entry),out var location));
            Assert.That(Vector3.Distance(location,level.Entry),Is.LessThan(.01f));
            if (region == Region.Home)
            {
                for (int i = 0; i <= 10; i++)
                {
                    var onBridge = Island.BridgeHead+LightStation.Span*(i/10f);
                    Assert.That(grid.Locate(grid.Project(onBridge),out var at));
                    Assert.That((at-onBridge).magnitude,Is.LessThan(.03f));
                }
                Assert.That(grid.Locate(grid.Project(level.Beacon.Target),out var ground));
                Assert.That(ground.y,Is.EqualTo(Island.BeaconPoint.y).Within(.025f));
            }
            if (region == Region.Harbor)
            {
                var at = level.Boarding.position;
                Assert.That(grid.Surface(at.x,at.z,out float h,out _),Is.EqualTo(SurfaceKind.Deck));
                Assert.That(h,Is.EqualTo(at.y).Within(.02f));
            }
        }

        [UnityTest]
        public IEnumerator IncrementalLandscapePersistsWhilePinsReflectCurrentResources()
        {
            var island = new Level(root,Region.Wilds,paint);
            island.Arrive(new Adventure(10),0,false);
            var sheet = new IslandChart(island);
            sheet.Prepare(0);
            Assert.That(sheet.Progress,Is.InRange(.001f,.01f));
            Assert.That(sheet.Terrain == null);
            sheet.Prepare(long.MaxValue);
            var texture = sheet.Terrain;
            Assert.That(texture && !texture.isReadable);
            var visitor = island.Entry+Y(1.6f);
            sheet.Open(island,null,visitor,null);
            sheet.Select(ChartLayer.Resources);
            var row = sheet.Rows.Find(t => t.point.Site.Kind == Item.Iron);
            Assert.That(row.count,Is.GreaterThan(1));
            row.point.Site.Deplete(0);
            sheet.Close();
            sheet.Open(island,null,visitor,null);
            sheet.Select(ChartLayer.Resources);
            var next = sheet.Rows.Find(t => t.point.Site.Kind == Item.Iron);
            Assert.That(next.point.Available);
            Assert.That(next.count,Is.EqualTo(row.count-1));
            var old = sheet.Nearby(sheet.Grid.Project(row.point.Target),.01f);
            Assert.That(old.Matches(row.point) && !old.Available);
            Assert.That(sheet.Terrain,Is.SameAs(texture));
            sheet.Release();
            yield return null;
            yield return null;
            Assert.That(texture == null);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ReGame.Core;
using UnityEngine;
using UnityEngine.TestTools;
using static ReGame.Art;

namespace ReGame.Tests
{
    public sealed class LanternTests
    {
        private Transform root;
        private Palette paint;
        private Camera view;

        [SetUp]
        public void SetUp()
        {
            root = Node(null,"Festival fixture");
            paint = new Palette();
            view = Node(root,"Dialogue view").gameObject.AddComponent<Camera>();
            view.enabled = false;
        }

        [TearDown]
        public void TearDown()
        {
            Shader.SetGlobalInteger("_WindLanternCount",0);
            Object.Destroy(root.gameObject);
            paint.Dispose();
        }

        [TestCase(Region.Harbor,1)]
        [TestCase(Region.Wilds,2)]
        public void EveryClockHasAnAccessibleFaceAndMapPoint(Region region, int count)
        {
            var level = new Level(root,region,paint);
            level.Arrive(new Adventure(1),0,false);
            var chart = ChartPoint.Inspect(level,null);
            Assert.That(level.Keepers.Count,Is.EqualTo(count));
            foreach (var k in level.Keepers)
            {
                Assert.That(PrismBoard.For(k.Site).Region,Is.EqualTo(region));
                Assert.That(chart.FindAll(pin => pin.Keeper == k && pin.Target == k.Target).Count,Is.EqualTo(1));
                foreach (float aspect in new[] { 4f/3,16f/9 })
                {
                    view.aspect = aspect;
                    for (int t = 0; t <= 12; t++)
                    {
                        k.Animate(t);
                        k.Portrait(view,t,1);
                        Assert.That(Sight.Visible(view.transform.position,k.Target,k.Root));
                        float height = k.Site == ClockSite.Quarry ? 2.29f : 2.13f;
                        Assert.That(view.WorldToViewportPoint(k.Root.position+Y(height)).y,Is.LessThan(.99f));
                        Assert.That(view.WorldToViewportPoint(k.Target).y,Is.GreaterThan(.39f));
                    }
                }
            }
        }

        private static Adventure Seven()
        {
            var game = new Adventure(1);
            game.Visit(Region.Wilds);
            game.Visit(Region.Harbor);
            for (int i = 0; i < PrismBoard.Count; i++)
            {
                var site = (ClockSite)i;
                var board = PrismBoard.For(site);
                for (int k = 0; k < board.Mirrors && !game.Repaired(site); k++)
                    game.RotateMirror(site,board.Region,board.Trace(game.Turns(site)).Hint);
            }
            Assert.That(game.SetLanterns(Region.Harbor,true),Is.EqualTo(Result.Ok));
            return game;
        }

        [UnityTest]
        public IEnumerator ReplayingAndLeavingTheFestivalReusesThenReleasesItsMeshes()
        {
            var level = new Level(root,Region.Harbor,paint);
            level.Arrive(new Adventure(1),0,false);
            Assert.That(level.Festival,Is.Null);
            var game = Seven();
            level.ApplyHarbor(game,true);
            level.UpdateLamps(level.Entry);
            Assert.That(Shader.GetGlobalInteger("_WindLanternCount"),Is.GreaterThan(0));
            var festival = level.Festival;
            var models = festival.Root.GetComponentsInChildren<RuntimeMesh>();
            Assert.That(models,Is.Not.Empty);
            var old = new List<Mesh>();
            foreach (var item in models)
            {
                Assert.That(item.Value.isReadable,Is.False);
                old.Add(item.Value);
            }
            level.Step(23);
            level.Step(24.2f);
            for (int angle = 0; angle < LanternFestival.Views; angle++)
            {
                festival.View(view,angle,0);
                Vector3 position = view.transform.position;
                Assert.That(Physics.CheckSphere(position,.23f,Hero.SceneryMask),Is.False);
                level.Step(27+angle);
                festival.View(view,angle,0);
                Assert.That(view.transform.position,Is.EqualTo(position));
            }
            game.SetLanterns(Region.Harbor,false);
            level.ApplyHarbor(game,false);
            Assert.That(level.FestivalActive,Is.False);
            Assert.That(Shader.GetGlobalInteger("_WindLanternCount"),Is.Zero);
            game.SetLanterns(Region.Harbor,true);
            level.Arrive(game,1,false);
            CollectionAssert.AreEquivalent(models,level.Festival.Root.GetComponentsInChildren<RuntimeMesh>());
            Assert.That(Shader.GetGlobalInteger("_WindLanternCount"),Is.GreaterThan(0));
            Object.Destroy(level.Root.gameObject);
            yield return null;
            yield return null;
            foreach (var item in old) Assert.That(!item);
        }
    }
}

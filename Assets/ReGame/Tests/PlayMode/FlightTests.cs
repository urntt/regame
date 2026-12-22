using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ReGame.Core;
using UnityEngine;
using UnityEngine.TestTools;
using static ReGame.Art;

namespace ReGame.Tests
{
    public sealed class FlightTests
    {
        private Transform world;
        private Camera eyes;
        private Palette paint;

        [SetUp]
        public void SetUp()
        {
            world = Node(null,"Test course");
            paint = new Palette();
            eyes = Node(world,"Flight lens").gameObject.AddComponent<Camera>();
            eyes.enabled = false;
            eyes.aspect = 4f/3;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(world.gameObject);
            paint.Dispose();
        }

        [TestCase(SkyRoute.Sunrise,59)]
        [TestCase(SkyRoute.Gorge,83)]
        public void FlightViewKeepsThePilotAndFirstHoopInFrame(SkyRoute route, float fov)
        {
            var f = new Flight(route);
            var scene = new Airway(world,paint,f.Course,Finish.Twilight,2);
            scene.Reset();
            scene.Pose(f,eyes,fov,0,false,0);
            var pilot = scene.Root.Find("Sky courier");
            var controls = scene.Root.Find("Wing grips");
            Assert.That(pilot.gameObject.activeSelf && !controls.gameObject.activeSelf);
            void Visible(Vector3 point)
            {
                Vector3 p = eyes.WorldToViewportPoint(point);
                Assert.That(p.x,Is.InRange(.02f,.98f));
                Assert.That(p.y,Is.InRange(.02f,.98f));
                Assert.That(p.z,Is.GreaterThan(eyes.nearClipPlane));
            }
            Visible(pilot.TransformPoint(SkySail.Tip));
            Visible(pilot.TransformPoint(Y(-1.6f)));
            var gate = scene.Next(f);
            Visible(gate);
            Assert.That(eyes.fieldOfView,Is.EqualTo(fov).Within(.01f));
            scene.Pose(f,eyes,fov,0,true,0);
            Assert.That(!pilot.gameObject.activeSelf && controls.gameObject.activeSelf);
            Visible(gate);
            Assert.That(eyes.transform.position,Is.EqualTo(scene.Position(f)));
            Assert.That(eyes.WorldToViewportPoint(gate).y,Is.EqualTo(.5f).Within(.005f));
            f.Advance(new Rudder(1,-1,true),.25);
            scene.Pose(f,eyes,fov,0,true,1);
            Assert.That(Quaternion.Angle(eyes.transform.rotation,Quaternion.identity),Is.LessThan(.01f));
            Assert.That(eyes.fieldOfView,Is.EqualTo(fov).Within(.01f));
        }

        [UnityTest]
        public IEnumerator RetriesShareGeometryAndReturningReleasesInactiveModels()
        {
            var route = SkyRoute.Gorge;
            var scene = new Airway(world,paint,FlightCourse.For(route),Finish.Lagoon,1);
            var models = scene.Root.GetComponentsInChildren<RuntimeMesh>(true);
            var meshes = new List<Mesh>();
            foreach (var model in models) meshes.Add(model.Value);
            Assert.That(meshes.Count,Is.GreaterThan(10));
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var f = new Flight(route);
                scene.Reset();
                for (int i = 0; i < 36; i++)
                {
                    f.Advance(new Rudder(-1,0,true),.2);
                    scene.Pose(f,eyes,68,1,i%2 == 0,3);
                }
                Assert.That(f.Passed,Is.GreaterThan(1));
                CollectionAssert.AreEquivalent(models,scene.Root.GetComponentsInChildren<RuntimeMesh>(true));
            }
            scene.Root.gameObject.SetActive(false);
            Object.Destroy(scene.Root.gameObject);
            yield return null;
            yield return null;
            foreach (Mesh native in meshes) Assert.That(native == null);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ReGame.Core;
using UnityEngine;
using UnityEngine.TestTools;
using static ReGame.Art;

namespace ReGame.Tests
{
    public sealed class FittingTests
    {
        private Transform root;
        private Palette paint;
        private Camera view;

        [SetUp]
        public void SetUp()
        {
            root = Node(null,"Equipment fixture");
            paint = new Palette();
            view = Node(root,"Lens").gameObject.AddComponent<Camera>();
            view.enabled = false;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(root.gameObject);
            paint.Dispose();
        }

        [UnityTest]
        public IEnumerator PreviewChangesDoNotLeaveMeshesOrColliders()
        {
            var room = new FittingStage(root,paint,default,Finish.Hearth);
            var old = new List<Mesh>();
            for (int i = 1; i <= 24; i++)
            {
                foreach (var mesh in room.Root.GetComponentsInChildren<RuntimeMesh>())
                    if (mesh.name is "Traveler preview" or "Try weapon" or "Vault jewel") old.Add(mesh.Value);
                room.Try(new Loadout(i%4,(i/4)%4,(Relic)(i%5)));
                room.Pose(view,i,.5f);
            }
            Assert.That(old.Count,Is.GreaterThan(48));
            Assert.That(room.Root.GetComponentsInChildren<Collider>(true),Is.Empty);
            yield return null;
            yield return null;
            foreach (var mesh in old) Assert.That(!mesh,"Superseded character still has a mesh.");
            old.Clear();
            foreach (var mesh in room.Root.GetComponentsInChildren<RuntimeMesh>(true)) old.Add(mesh.Value);
            Assert.That(old.Count,Is.EqualTo(5));
            room.Release();
            yield return null;
            yield return null;
            foreach (var mesh in old) Assert.That(!mesh,"Closed fitting room retained a mesh.");
        }

        [Test]
        public void TurningAndZoomAreIndependentOfTheWorldCameraRig()
        {
            var kit = new Loadout(3,3,Relic.Eclipse);
            var room = new FittingStage(root,paint,kit,Finish.Orchard);
            room.Pose(view,0,1);
            var start = view.transform.position;
            float angle = room.Yaw;
            room.Adjust(-730,12,false);
            room.Pose(view,1,1);
            EqView(1);
            Assert.That(Mathf.DeltaAngle(angle,room.Yaw),Is.EqualTo(-10).Within(.01f));
            room.Adjust(94,-40,false);
            room.Pose(view,2,0);
            EqView(0);
            room.Adjust(30,.5f,true);
            Assert.That(room.Yaw,Is.EqualTo(angle));
            Assert.That(room.Kit,Is.EqualTo(kit));

            void EqView(float zoom)
            {
                Assert.That(room.Zoom,Is.EqualTo(zoom));
                Assert.That(view.transform.position.y,Is.EqualTo(start.y).Within(.001f));
                Assert.That(view.transform.position.z,zoom > 0 ? Is.GreaterThan(start.z) : Is.EqualTo(start.z));
            }
        }

        [UnityTest]
        public IEnumerator ChangingArmorReplacesOnlyTheFirstPersonSleeveAndBody()
        {
            var hero = new Hero(root,view,paint);
            hero.Warp(Vector3.zero);
            hero.Equip(Tool.Sword,3);
            hero.Pose(0);
            yield return null;
            var previous = view.GetComponentInChildren<RuntimeMesh>().Value;
            int oldCount = previous.vertexCount;
            hero.Dress(3);
            hero.Pose(0);
            yield return null;
            yield return null;
            Assert.That(!previous);
            Assert.That(view.GetComponentsInChildren<RuntimeMesh>().Length,Is.EqualTo(1));
            Assert.That(view.GetComponentInChildren<RuntimeMesh>().Value.vertexCount,Is.GreaterThan(oldCount));
            int weapons = 0;
            foreach (var part in root.GetComponentsInChildren<RuntimeMesh>(true))
                if (part.name == "Weapon") weapons++;
            Assert.That(weapons,Is.EqualTo(1));
            hero.Third = true;
            hero.Pose(.016f);
            Assert.That(view.GetComponentsInChildren<RuntimeMesh>(),Is.Empty);
        }
    }
}

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static ReGame.Art;

namespace ReGame.Tests
{
    public sealed class ResourceTests
    {
        [Test]
        public void OnlyUpdatableGeometryAndCollidersKeepCpuData()
        {
            var root = Node(null,"Mesh access");
            var paint = new Palette();
            try
            {
                var draft = new MeshDraft();
                draft.Block(Vector3.zero,Vector3.one,Teal);
                var solid = draft.Spawn(root,"House",paint.Surface);
                var wings = draft.Spawn(root,"Ray",paint.Surface,mutable:true);
                var ground = draft.Spawn(root,"Terrain",paint.Surface,collision:true);
                var mesh = wings.GetComponent<RuntimeMesh>().Value;
                Assert.That(solid.GetComponent<RuntimeMesh>().Value.isReadable,Is.False);
                Assert.That(ground.GetComponent<MeshCollider>().sharedMesh.isReadable);
                Assert.That(mesh.isReadable);
                int initial = mesh.vertexCount;
                draft.Block(Vector3.right,Vector3.one,Gold);
                draft.Write(mesh);
                Assert.That(mesh.vertexCount,Is.EqualTo(initial*2));
            }
            finally
            {
                Object.Destroy(root.gameObject);
                paint.Dispose();
            }
        }

        [UnityTest]
        public IEnumerator ReplacingFirstPersonToolsReleasesUnseenModels()
        {
            var world = Node(null,"Weapon test");
            var paint = new Palette();
            try
            {
                Camera view = Node(world,"Eyes").gameObject.AddComponent<Camera>();
                view.enabled = false;
                var hero = new Hero(world,view,paint);
                hero.Pose(0);
                hero.Equip(Tool.Axe,0);
                Mesh previous = null;
                foreach (var model in world.GetComponentsInChildren<RuntimeMesh>(true))
                    if (model.name == "Weapon" && !model.gameObject.activeInHierarchy) previous = model.Value;
                Assert.That(previous != null,"Expected a hidden weapon to replace.");
                for (int i = 0; i < 6; i++) hero.Equip((Tool)(i%3),1);
                yield return null;
                yield return null;
                Assert.That(!previous,"The replaced third-person weapon survived even though the view stayed in first person.");
            }
            finally
            {
                Object.Destroy(world.gameObject);
                paint.Dispose();
            }
        }

        [UnityTest]
        public IEnumerator DeletingAHiddenParentFreesNewGeometry()
        {
            var hidden = Node(null,"Invisible root");
            var paint = new Palette();
            hidden.gameObject.SetActive(false);
            var draft = new MeshDraft();
            draft.Block(Vector3.zero,Vector3.one,Teal);
            var child = draft.Spawn(hidden,"Hidden piece",paint.Surface);
            Mesh mesh = child.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(hidden.gameObject);
            paint.Dispose();
            yield return null;
            yield return null;
            Assert.That(!mesh,"New meshes must be released even when the parent was never made visible.");
        }
    }
}

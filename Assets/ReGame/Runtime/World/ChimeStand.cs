using System;
using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A suspended set of tubes. The lit ring reflects the permanent collection flag.</summary>
    internal sealed class ChimeStand
    {
        public readonly Chime Id;
        public readonly Transform Root;
        public Vector3 Target => Root.position+Y(1.46f);
        private readonly Transform pendulum, halo;
        private float struck;
        private static readonly Color32 Cobalt = C(0x235e87);

        public ChimeStand(Island land, Chime id)
        {
            Id = id;
            var (position,yaw) = id switch
            {
                Chime.Mill => (land.Point(10.39f,17.66f),211f),
                Chime.Grove => (land.Point(-18.77f,6.84f),123f),
                Chime.Bluff => (land.Point(1.87f,-19.24f),-5f),
                Chime.Pier => (V(-32.97f,.111f,4.57f),136f),
                Chime.Clock => (V(-3.64f,.032f,14.82f),155f),
                Chime.Camp => (land.Point(-8.56f,-38.53f),42f),
                Chime.Quarry => (land.Point(21.1f,-23.96f),213f),
                Chime.Ruins => (land.Point(5.59f,20.56f),237f),
                _ => throw new ArgumentOutOfRangeException(nameof(id))
            };
            Root = Node(land.Root,"Wind chime / "+id,position,Turn(yaw));
            var m = new MeshDraft(4500);
            m.Cone(Y(-.38f),Y(.16f),.71f,.624f,Iron,8);
            m.Cone(Y(.16f),Y(.23f),.63f,.51f,Steel,8);
            m.Pipe(Y(.23f),Y(.298f),.51f,Brass,8);
            m.Cone(Y(.29f),Y(.43f),.49f,.357f,Cobalt,8);
            m.Pipe(Y(.43f),Y(.472f),.368f,Gold,8);
            m.Gem(Y(.57f),V(.167f,.192f,.167f),Aqua,6,2,0);
            for (int side = -1; side <= 1; side+=2)
            {
                var basePoint = V(side*.42f,.21f,0);
                var shoulder = V(side*.712f,1.73f,0);
                var top = V(side*.407f,2.34f,0);
                m.Beam(basePoint,shoulder,.116f,.126f,Cobalt);
                m.Beam(shoulder,top,.11f,.126f,Gold);
                m.Beam(top,Y(2.57f),.123f,.132f,Cobalt);
                m.Gem(shoulder,V(.117f,.177f,.132f),Brass,6,2,0);
                m.Gem(shoulder+Vector3.forward*.093f,V(.087f,.117f,.074f),LightTeal,6,2,0);
                m.Gem(top,V(.093f,.098f,.106f),Gold,6,2,0);
                m.Pipe(basePoint,basePoint+Y(.23f),.124f,Brass,8);
            }
            m.Glow = .62f;
            m.Gem(Y(2.58f),V(.164f,.23f,.177f),Gold,6,2,0);
            m.Spawn(Root,"Lyre",land.Paint.Surface);
            Capsule(Root,.435f,2.36f);

            m = new MeshDraft(2400);
            m.Pipe(Vector3.zero,Y(-.223f),.032f,Brass,6);
            m.Cone(Y(-.42f),Y(-.182f),.449f,.109f,Teal,9);
            m.Pipe(Y(-.42f),Y(-.39f),.462f,Gold,9);
            for (int k = 0; k < 5; k++)
            {
                Vector3 anchor = Polar(k*Mathf.PI*.4f,.308f)-Y(.41f);
                float drop = .82f+.074f*((k*2+(int)id)%5);
                m.Pipe(anchor,anchor-Y(.205f),.012f,Walnut,5);
                m.Pipe(anchor-Y(.17f),anchor-Y(drop),.058f,k%2 == 0 ? Gold : Steel,7);
                m.Pipe(anchor-Y(drop-.08f),anchor-Y(drop-.034f),.064f,Cobalt,7);
            }
            m.Pipe(Y(-.41f),Y(-1.39f),.024f,Brass,5);
            m.Glow = .77f;
            m.Gem(Y(-1.435f),V(.138f,.238f,.138f),Gold,5,2,0);
            pendulum = m.Spawn(Root,"Resonators",land.Paint.Surface);
            pendulum.localPosition = Y(2.54f);

            m = new MeshDraft { Glow = .91f };
            m.Ring(Vector3.zero,Vector3.up,.788f,.031f,Aqua,24);
            for (int i = 0; i < 4; i++) m.Gem(Polar(i*Mathf.PI/2,.788f),V(.058f,.121f,.058f),Aqua,5,2,0);
            halo = m.Spawn(Root,"Echo",land.Paint.Surface,false,false);
            halo.gameObject.SetActive(false);
        }

        public float Score(Hero hero) => Sight.Score(hero,Target,.71f,.892f,3.18f,Root);

        public void Light(bool play)
        {
            halo.gameObject.SetActive(true);
            struck = play ? 1 : 0;
        }

        public void Animate(float time)
        {
            float t = time+(int)Id*2.44f;
            float amplitude = 3.9f+struck*16;
            pendulum.localRotation = Rot(amplitude*.37f*Mathf.Cos(t*1.48f),17*time,
                amplitude*Mathf.Sin(t*2.71f)+struck*6f*Mathf.Sin(t*10f));
            halo.localPosition = Y(.54f+.093f*Mathf.Sin(t*2.7f));
            halo.localRotation = Turn(31*t);
            struck = Mathf.MoveTowards(struck,0,Time.unscaledDeltaTime*1.55f);
        }
    }

    internal sealed partial class Level
    {
        public readonly List<ChimeStand> Bells = new List<ChimeStand>();

        public ChimeStand Find(Chime id)
        {
            foreach (var stand in Bells) if (stand.Id == id) return stand;
            return null;
        }
    }
}

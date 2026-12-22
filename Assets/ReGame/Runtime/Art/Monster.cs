using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed class Monster
    {
        public readonly Transform Root;
        private readonly Transform body, halo;
        private readonly Beast kind;
        private readonly Leviathan dragon;
        private readonly Transform[] arms = new Transform[2], legs = new Transform[2], wings = new Transform[2];
        private readonly Renderer[] parts;
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        private float previousFlash, stride;

        public Monster(Transform parent, Palette paint, Beast kind, bool eclipse = false)
        {
            this.kind = kind;
            Root = Node(parent,kind.ToString());
            if (kind == Beast.Leviathan)
            {
                dragon = new Leviathan(Root,paint);
                parts = Root.GetComponentsInChildren<Renderer>();
                return;
            }
            var m = new MeshDraft();
            Bestiary.Body(m,kind,eclipse);
            body = m.Spawn(Root,"Body",paint.Surface);
            for (int i = 0; i < 2; i++)
            {
                int side = i*2-1;
                m = new MeshDraft();
                Bestiary.Arm(m,kind,side,eclipse);
                Transform limb = m.Spawn(body,"Limb",paint.Surface);
                arms[i] = limb;
                limb.localPosition = kind switch
                {
                    Beast.Moss => V(.362f*side,.146f,0),
                    Beast.Wisp => V(.402f*side,.079f,0),
                    Beast.Guard => V(1.224f*side,2.298f,0),
                    _ => V(1.017f*side,2.572f,0)
                };
                if (kind == Beast.Guard)
                {
                    m = new MeshDraft();
                    Bestiary.Boot(m);
                    legs[i] = m.Spawn(body,"Feet",paint.Surface);
                    legs[i].localPosition = V(.508f*side,1.079f,0);
                }
                if (kind == Beast.Warden)
                {
                    m = new MeshDraft();
                    Bestiary.Wing(m,side,eclipse);
                    wings[i] = m.Spawn(body,"Wing",paint.Surface);
                    wings[i].localPosition = V(.68f*side,2.559f,-.451f);
                }
            }
            if (kind == Beast.Warden)
            {
                m = new MeshDraft();
                Bestiary.Halo(m,eclipse);
                halo = m.Spawn(body,"Halo",paint.Surface,false,false);
                halo.localPosition = V(0,3.088f,-1.194f);
            }
            parts = Root.GetComponentsInChildren<Renderer>();
        }

        public void Pose(float t, float dt, float speed, float charge, float recovery, float hit, bool rage)
        {
            float action = Mathf.SmoothStep(0,1,charge);
            float snap = Mathf.Clamp01(recovery*3.3f);
            stride += dt*speed*3.5f;
            float step = Mathf.Sin(stride)*Mathf.Clamp01(speed);
            float breath = Mathf.Sin(3*t);
            switch (kind)
            {
                case Beast.Leviathan:
                    dragon.Pose(t,speed,action,snap,rage);
                    break;
                case Beast.Moss:
                    float hop = Mathf.Abs(step);
                    body.localPosition = Y(.08f + hop*.271f + snap*.15f - action*.081f);
                    body.localScale = V(1+action*.19f,1+breath*.037f-action*.28f+hop*.063f,1+action*.15f);
                    body.localRotation = Rot(action*13-snap*22,0,step*9);
                    arms[0].localRotation = Rot(step*18,0,0);
                    arms[1].localRotation = Rot(-step*18,0,0);
                    break;
                case Beast.Wisp:
                    body.localPosition = Y(1.416f + breath*.216f + action*.369f);
                    body.localRotation = Rot(speed*3-action*19+snap*16,0,Mathf.Sin(t*2)*10);
                    for (int i = 0; i < 2; i++)
                        arms[i].localRotation = Rot(0,0,(i*2-1)*(Mathf.Sin(t*9)*17+action*24));
                    break;
                case Beast.Guard:
                    body.localPosition = Y(Mathf.Abs(step)*.102f + breath*.021f - snap*.224f);
                    body.localRotation = Rot(speed*2-action*12+snap*15,step*5,step*3);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i*2-1;
                        legs[i].localRotation = Rot(step*s*26,0,0);
                        arms[i].localRotation = Rot(-step*s*24-action*122-snap*41,0,s*(action*25+8));
                    }
                    break;
                case Beast.Warden:
                    body.localPosition = Y(.195f+breath*.153f+action*.598f-snap*.176f);
                    body.localRotation = Rot(speed*1.36f-action*7+snap*16,5*breath,0);
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i*2-1;
                        arms[i].localRotation = Rot(-7+breath*6-action*35-snap*18,0,s*(11+action*44));
                        wings[i].localRotation = Rot(0,s*(14+Mathf.Sin(3*t)*14),s*(action*14+breath*7));
                    }
                    halo.localRotation = Rot(0,0,t*(rage ? -42 : 16));
                    break;
            }
            float flash = Mathf.Clamp01(Mathf.Max(0,hit-.073f)*6.1f+action*.044f+(rage ? .041f : 0));
            if (Mathf.Abs(flash-previousFlash) < .001f) return;
            previousFlash = flash;
            block.SetFloat("_Flash",flash);
            foreach (var part in parts) part.SetPropertyBlock(block);
        }
    }
}

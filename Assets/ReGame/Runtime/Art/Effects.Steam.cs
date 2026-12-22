using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Effects
    {
        private Vector3 plumeOrigin, plumeDirection;
        private float plumeAge, plumeLength, plumeAngle;
        private int plumeSectors;
        private bool molten;

        // A single boss can exhale at a time. The sectors are frozen at impact, even as the head turns away.
        public void Scald(Vector3 origin, Vector3 direction, Telegraph area, bool angry)
        {
            plumeOrigin = origin;
            plumeDirection = direction;
            plumeLength = area.Radius;
            plumeSectors = area.Sectors;
            plumeAngle = area.HalfAngle;
            molten = angry;
            plumeAge = 0;
        }

        private void Steam(float dt)
        {
            const float lifetime = .545f;
            plumeAge += dt;
            if (plumeAge >= lifetime) { plumeLength = 0; return; }
            float t = plumeAge/lifetime;
            float strength = 1-t*t;
            float head = Mathf.Clamp01(t*4.9f);
            float tail = t*t*.84f;
            var mist = C(molten ? 0xff6221 : 0x49dfff,(byte)(119*strength));
            var arc = C(molten ? 0xffaa42 : 0x36dfec,(byte)(183*strength));
            var foam = C(0xffecbe,(byte)(196*strength));
            const int ribbons = 7;
            for (int s = 0; s < plumeSectors; s++)
            {
                var axis = Turn(s*360f/plumeSectors)*plumeDirection;
                for (int i = -ribbons/2; i <= ribbons/2; i++)
                {
                    float phase = t*13+i;
                    float half = i*2f/ribbons;
                    var dir = Turn(half*plumeAngle)*axis;
                    var side = Vector3.Cross(Vector3.up,dir);
                    bool center = i == 0;
                    Vector3 previous = default, edge = default;
                    for (int j = 0; j <= 14; j++)
                    {
                        float u = Mathf.Lerp(tail,head,j/14f);
                        float r = Mathf.Lerp(.83f,plumeLength,u);
                        float height = (s == 0 ? 1.74f : .91f)*Mathf.Exp(-u*6f);
                        float angle = phase-u*18;
                        float ripple = Mathf.Sin(u*Mathf.PI);
                        var p = plumeOrigin+dir*r+side*(.28f*Mathf.Cos(angle)*ripple)+
                            Y(.23f+height+(.49f+.29f*Mathf.Sin(angle))*ripple);
                        float w = (.11f+.31f*ripple)*(1-.26f*Mathf.Abs(half))*strength;
                        var strip = w*(side+Y(.57f*Mathf.Cos(angle)));
                        if (j > 0)
                        {
                            drawing.Quad(previous-edge,previous+edge,p+strip,p-strip,mist);
                            drawing.Quad(previous,previous+Y(w*.8f),p+Y(w*.76f),p,center ? foam : arc);
                        }
                        previous = p;
                        edge = strip;
                    }
                }
                float start = Mathf.Atan2(axis.x,axis.z)-plumeAngle*Mathf.Deg2Rad;
                drawing.Ring(plumeOrigin+Y(.31f),Vector3.up,head*plumeLength,.26f*strength,foam,22,start,
                    plumeAngle*2*Mathf.Deg2Rad);
            }
        }
    }
}

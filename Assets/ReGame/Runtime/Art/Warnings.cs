using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Warnings
    {
        /// <summary>The outline is fixed at the hit boundary. An inner stripe reaches it at the instant of impact.</summary>
        public static void Draw(MeshDraft mesh, Island land, Enemy enemy, float time)
        {
            Telegraph attack = enemy.Attack;
            float t = enemy.Charge;
            Color32 red = t < .78f ? C(0xff382d,245) : C(0xffb03f,255);
            Color32 soft = C(0xf32944,(byte)(62+t*65));
            Vector3 Floor(Vector3 p) => land.Point(p.x,p.z) + Y(.117f);
            Vector3 left = Vector3.Cross(enemy.Direction,Vector3.up);
            if (enemy.Move == Pattern.Rush)
            {
                Vector3 side = left*attack.Radius;
                if (enemy.RushLine.sqrMagnitude < .0001f) return;
                mesh.Beam(Floor(enemy.Position+side),Floor(enemy.Position-side),.18f,.05f,red);
                for (int i = 0; i < 20; i++)
                {
                    var a = Vector3.Lerp(enemy.Position,enemy.End,i*.05f);
                    var b = Vector3.Lerp(enemy.Position,enemy.End,(i+1)*.05f);
                    mesh.Quad(Floor(a-side),Floor(b-side),Floor(b+side),Floor(a+side),
                        i < 20*t ? C(0xf02c38,151) : soft);
                    mesh.Beam(Floor(a-side),Floor(b-side),.137f,.06f,red);
                    mesh.Beam(Floor(a+side),Floor(b+side),.137f,.06f,red);
                    if (i%4 == 0)
                    {
                        var tip = Floor(b)+Y(.047f);
                        mesh.Beam(tip,Floor(a-side*.4f),.08f,.064f,Cream);
                        mesh.Beam(tip,Floor(a+side*.4f),.08f,.064f,Cream);
                    }
                }
                mesh.Beam(Floor(enemy.End+side),Floor(enemy.End-side),.18f,.05f,red);
            }
            else if (enemy.MarkCount > 0)
            {
                for (int i = 0; i < enemy.MarkCount; i++)
                {
                    Vector3 point = enemy.Marks[i];
                    float r = attack.Radius;
                    var core = Floor(point);
                    const int steps = 52;
                    for (int j = 0; j < steps; j++)
                    {
                        float angle = Mathf.PI*2/steps;
                        Vector3 a = Radial(j*angle), b = Radial((j+1)*angle);
                        Vector3 p = Floor(point+a*r), q = Floor(point+b*r);
                        mesh.Tri(core,p,q,soft);
                        mesh.Quad(p,q,Floor(point+b*(r-.13f)),Floor(point+a*(r-.13f)),red);
                        float reach = Mathf.Max(.09f,t*r);
                        mesh.Quad(Floor(point+a*reach),Floor(point+b*reach),
                            Floor(point+b*(reach-.087f)),Floor(point+a*(reach-.087f)),Cream);
                        if (j%4 == 0)
                            mesh.Tri(p+Y(.03f),q+Y(.03f),Floor(point+(a+b)*.392f*r),red);
                    }
                    if (enemy.Move is Pattern.Stars or Pattern.Storm)
                    {
                        mesh.Pipe(core,core+Y(6),.065f,C(0xff5958,170));
                        mesh.Gem(core+Y(1+(1-t)*6),V(.369f,.73f,.379f),Gold,6,2);
                    }
                }
            }
            else
            {
                Vector3 orb = enemy.Center+enemy.Direction*enemy.Spec.Radius;
                mesh.Gem(orb,Vector3.one*(.17f+.41f*t),C(0xff4a62,214),7,4);
                mesh.Ring(orb,enemy.Direction,.78f-.27f*t,.065f,Cream,26);
                if (enemy.Move == Pattern.Spiral)
                {
                    for (int i = 0; i < Combat.NovaRays; i++)
                    {
                        Vector3 v = Polar(i*Mathf.PI*2/Combat.NovaRays,1);
                        mesh.Beam(Floor(enemy.Position+v*1.36f),Floor(enemy.Position+v*(4.27f+t*1.87f)),
                            .089f,.045f,red);
                    }
                }
                else
                {
                    for (int i = -enemy.Spread; i <= enemy.Spread; i++)
                    {
                        Vector3 path = enemy.ShotDirection(i).Flat().normalized;
                        for (int j = 0; j < 13; j++)
                        {
                            Vector3 p = enemy.Position+path*(j*.9f+Mathf.Repeat(time*3,.9f));
                            mesh.Beam(Floor(p),Floor(p+path*.48f),.078f,.044f,red);
                        }
                    }
                }
            }
        }
    }
}

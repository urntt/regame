using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using Random = System.Random;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Bake two-gate sections separately so the camera can cull the islands behind us.</summary>
    internal sealed class Skerries
    {
        private readonly Transform root;
        private readonly Palette paint;
        private readonly FlightCourse course;
        private readonly bool gorge;
        private readonly Random random;
        private readonly List<Transform> rotors = new List<Transform>();
        private readonly List<(Transform ship, Vector3 origin)> ships = new List<(Transform,Vector3)>();
        private readonly MeshDraft land = new MeshDraft(38000), water = new MeshDraft(1560);

        public Skerries(Transform root, Palette paint, FlightCourse course)
        {
            this.root = root;
            this.paint = paint;
            this.course = course;
            gorge = course.Route == SkyRoute.Gorge;
            random = new Random(gorge ? 1804 : 207);
            for (int i = 0; i <= course.Length+3; i+=2)
            {
                land.Clear();
                water.Clear();
                int part = i/2;
                for (int j = 0; j < 2; j++)
                {
                    float z = (i+j+.65f)*course.Gap;
                    course.Center(z,out float x,out float y);
                    Vector3 p = V(x,y,z);
                    CloudBanks(p);
                    int side = (i+j)%2 == 0 ? 1 : -1;
                    int stage = i+j;
                    if (gorge) Canyon(p,side,stage);
                    else Gardens(p,side,stage);
                    if (stage == course.Length-1 || stage == 0 || stage == 7 || stage == 18 ||
                        gorge && stage == 26)
                        Viaduct(p,stage == course.Length-1 || stage == 0);
                    if (stage%6 == 0) Airliner(p,-side);
                }
                land.Spawn(root,"Cloudbank "+part,paint.Surface,false,false);
                if (water.Count > 0) water.Spawn(root,"Falls "+part,paint.Falls,false,false);
            }
        }

        private void Airliner(Vector3 p, int side)
        {
            var position = p+V(side*55,gorge ? 26 : -6,12);
            var ship = Node(root,"Ferry",position,Turn(186+side*55));
            ship.localScale = Vector3.one*1.53f;
            rotors.Add(Airship.Build(ship,paint,side == 1 ? Teal : Coral));
            ships.Add((ship,position));
        }

        public void Step(float time)
        {
            for (int i = 0; i < rotors.Count; i++)
                rotors[i].localRotation = Rot(0,0,time*167);
            for (int i = 0; i < ships.Count; i++)
            {
                var (ship,origin) = ships[i];
                ship.localPosition = origin+V(1.78f*Mathf.Cos(time*.455f+i),1.94f*Mathf.Sin(time*.64f+i),0);
            }
        }

        private void CloudBanks(Vector3 p)
        {
            var baseColor = gorge ? C(0xffcbb4) : C(0xf8fcff);
            for (int i = 0; i < 6; i++)
            {
                float x = (i-2.5f)*47+random.Range(-14,14);
                float y = -random.Range(63,86);
                if ((i == 0 || i == 5) && random.Next(3) == 0) y = random.Range(22,56);
                var at = p+V(x,y,random.Range(-18,18));
                for (int j = 0; j < 4; j++)
                {
                    float size = random.Range(11,23);
                    land.Gem(at+V(random.Range(-20,20),random.Range(-9,4),random.Range(-15,15)),
                        V(size*1.61f,size*.674f,size),baseColor,7,4,.055f);
                }
            }
        }

        private void Gardens(Vector3 p, int side, int stage)
        {
            float size = random.Range(11.76f,21);
            float offset = FlightCourse.HalfWidth+size+random.Range(13,25);
            var at = p+V(offset*side,stage%3==1 ? 11 : random.Range(-15,-5),0);
            Plateau(at,size,side,stage,stage%3==1);
            if (stage%4 != 3)
            {
                Vector3 far = p+V(-side*random.Range(85,150),random.Range(-23,38),32);
                Plateau(far,random.Range(15,26),-side,stage+3,false);
            }
            if (stage%3 == 0) Undercroft(p);
        }

        private void Undercroft(Vector3 p)
        {
            Vector3 low = p-Y(49);
            land.Push(low,Turn(random.Range(-15,15)));
            land.Cone(Y(-47),Y(-5),6,29,Slate,9);
            land.Gem(Y(-3),V(31,5,31),gorge ? C(0xcf633d) : Leaf,12,4);
            for (int i = 0; i < 17; i++)
            {
                var point = Polar(2.413f*i,random.Range(3,23));
                CourseScenery.Tree(land,point,random.Range(.65f,1.4f),i,gorge);
            }
            land.Pop();
        }

        private void Plateau(Vector3 at, float radius, int side, int stage, bool spring)
        {
            Quaternion q = Turn(-side*115+random.Range(-14,9));
            land.Push(at,q);
            CourseScenery.Island(land,radius,gorge,stage);
            if (spring)
            {
                water.Push(at,q);
                CourseScenery.Cascade(land,water,radius);
                water.Pop();
            }
            land.Pop();
        }

        private void Canyon(Vector3 p, int side, int stage)
        {
            for (int bank = -1; bank <= 1; bank+=2)
            {
                if (bank != side && stage%5 < 2) continue;
                float y = bank == side ? random.Range(2,37) : random.Range(-18,21);
                var rock = p+V(bank*(FlightCourse.HalfWidth+random.Range(37,47)),y,0);
                land.Push(rock,Turn(-bank*110));
                CourseScenery.Cliffs(land,random,stage);
                if (stage%3 == 0 && bank == side)
                {
                    water.Push(rock,Turn(-bank*110));
                    CourseScenery.Cascade(land,water,18);
                    water.Pop();
                }
                land.Pop();
            }
            if (stage%5 == 1)
                Plateau(p+V(-side*82,26,12),21,-side,stage,true);
            if (stage%4 == 0) Undercroft(p);
        }

        private void Viaduct(Vector3 p, bool pennants)
        {
            land.Push(p);
            CourseScenery.Aqueduct(land,pennants,gorge);
            land.Pop();
        }
    }
}

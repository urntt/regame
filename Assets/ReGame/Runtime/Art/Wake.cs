using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Each ribbon follows sampled wing positions, including at high and low frame rates.</summary>
    internal sealed class Wake
    {
        private const int History = 48;
        private const float Reach = 7.8f;
        private readonly MeshDraft draft = new MeshDraft(1056);
        private readonly Mesh mesh;
        private readonly Vector3[,] stream = new Vector3[2,History];
        private readonly float[] distance = new float[History];
        private readonly Color32 silk;
        private int newest, count;
        private float last;

        public Wake(Transform root, Palette paint, Color32 silk)
        {
            this.silk = silk;
            mesh = draft.Spawn(root,"Slipstream",paint.Sparks,false,false,true).GetComponent<RuntimeMesh>().Value;
        }

        public void Clear()
        {
            count = newest = 0;
            last = -1;
            mesh.Clear();
        }

        public void Step(Transform pilot, Flight f, float rush, bool first)
        {
            if (f.Depth-last > .23f)
            {
                last = f.Depth;
                newest = (newest+1)%History;
                count = Mathf.Min(History,count+1);
            }
            distance[newest] = f.Depth;
            draft.Clear();
            for (int side = 0; side < 2; side++)
            {
                Vector3 tip = SkySail.Tip;
                if (side == 1) tip.x *= -1;
                stream[side,newest] = pilot.localPosition+pilot.localRotation*tip;
                var previous = stream[side,newest];
                Color32 color = silk;
                byte opacity = (byte)(94+75*rush);
                float radius = .037f+.026f*rush;
                color.a = opacity;
                Vector3 width = Y(radius);
                for (int i = 1; !first && i < count; i++)
                {
                    int j = (newest+History-i)%History;
                    float u = 1-Mathf.Clamp01((f.Depth-distance[j])/Reach);
                    var point = stream[side,j];
                    Color32 faded = silk;
                    faded.a = (byte)(u*u*opacity);
                    Vector3 taper = Y(u*radius);
                    draft.Quad(previous-width,previous+width,point+taper,point-taper,color,faded,Vector3.back);
                    width = taper;
                    previous = point;
                    color = faded;
                    if (u < .01f) break;
                }
            }
            // Streaks near the edges of the lens leave the approach to the next ring clear.
            for (int i = 0; i < 67; i++)
            {
                float a = i*2.408f;
                float r = 5.83f+(i*1.313f)%6;
                float z = Mathf.Repeat(i*4.8f-f.Depth,26)-6;
                float alpha = (25+96*rush)*Mathf.SmoothStep(0,1,(20-z)/9);
                Vector3 p = pilot.localPosition+V(r*Mathf.Cos(a)*1.33f,r*Mathf.Sin(a),z);
                Vector3 offset = V(-Mathf.Sin(a),Mathf.Cos(a),0)*.014f;
                var c = C(0xfff7e2,(byte)alpha);
                draft.Tri(p-offset,p+offset,p+Vector3.forward*(1.14f+rush*3.72f),c,c,C(0xfff7e2,0),Y(1));
            }
            draft.Write(mesh);
        }
    }
}

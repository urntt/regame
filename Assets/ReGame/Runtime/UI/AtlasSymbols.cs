using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void DrawChartBase(Rect paper)
        {
            Vector2 At(Vector3 point) => paper.position+chart.Grid.Project(point)*paper.width;
            float unit = paper.width/chart.Grid.Width;
            if (level.Zone == Region.Vault)
            {
                for (int k = 0; k < 16; k++)
                {
                    float a = Mathf.PI*k/8;
                    var p = At(Polar(a,11.89f));
                    var q = At(Polar(a,k%2 == 0 ? 8.42f : 5.51f));
                    ui.Line(paper.center.x,paper.center.y,q.x,q.y,Edge,3);
                    ui.Diamond(p.x,p.y,6,Edge);
                    ui.Diamond(p.x,p.y,3,Sea);
                }
            }
            if (level.Zone == Region.Wilds)
            {
                var a = At(Level.MiningTrack(0));
                for (int i = 1; i <= 27; i++)
                {
                    var b = At(Level.MiningTrack(i/27f));
                    ui.Line(a.x,a.y,b.x,b.y,C(0x594f3b),6);
                    ui.Line(a.x,a.y,b.x,b.y,C(0xdba858),2);
                    a = b;
                }
            }
            foreach (var town in level.TownHouses)
            {
                var p = At(town);
                ui.Diamond(p.x+1,p.y+2,13,C(0x694940));
                ui.Diamond(p.x,p.y,13,C(0xf5d695));
                ui.Diamond(p.x,p.y-1.5f,10,C(0xc96944));
            }
            foreach (var item in level.Houses)
            {
                if (item.Kind != Piece.Floor && item.Kind != Piece.Stairs) continue;
                var p = At(item.Root.position);
                float r = unit*Rules.Tile*.5f;
                ui.Fill(p.x-r,p.y-r,2*r,2*r,C(0xf0c783),2);
                ui.Border(p.x-r,p.y-r,2*r,2*r,C(0x93542d),1,2);
            }
            if (chart.Layer != ChartLayer.Resources)
            {
                foreach (var node in level.Sites)
                {
                    if (!node.Available) continue;
                    Vector2 p = At(node.Base);
                    if (node.Kind == Item.Wood)
                    {
                        float r = Mathf.Min(11,unit*1.25f);
                        ui.Fill(p.x-r,p.y-r+2,2*r,2*r,C(0x124945,207),r);
                        ui.Fill(p.x-r,p.y-r,2*r,2*r,C(0x27835d),r);
                        ui.Fill(p.x-.53f*r,p.y-r*.92f,r,r,C(0x62a958),r*.5f);
                    }
                    else if (node.Kind != Item.Berry)
                    {
                        ui.Diamond(p.x,p.y+2,4,C(0x3d4a54));
                        ui.Diamond(p.x,p.y,4,C(0xa2b6a1));
                    }
                }
            }
            ui.IconAt(Icon.Compass,paper.x+54,paper.y+64,68,Edge);
            ui.Mid(paper.x+31,paper.y+7,46,29,"N",16,Honey,true);
            float ruler = 10*unit, left = paper.x+26, y = paper.yMax-28;
            ui.Fill(left,y,ruler,2,Pale);
            for (int i = 0; i < 3; i++) ui.Fill(left+ruler*.5f*i-1,y-4,2,10,Pale);
            ui.Mid(left-12,y-28,ruler+24,24,"10 m",15,Pale,true,true);
        }

        private void DrawChartPins(Rect paper)
        {
            Vector2 At(Vector3 point) => paper.position+chart.Grid.Project(point)*paper.width;
            ChartPoint hot = null;
            if (paper.Contains(ui.Pointer))
                hot = chart.Nearby(AtlasFraction,PinRadius/paper.width);
            if (ui.Hot.Id == ActionId.FollowMark && ui.Hot.Value < chart.Rows.Count)
                hot = chart.Rows[ui.Hot.Value].point;
            void Symbol(ChartPoint point, float radius, bool selected)
            {
                var at = At(point.Target);
                Color edge = selected ? Honey : PinColor(point);
                if (selected)
                {
                    float halo = radius+4+1.78f*Mathf.Sin(worldTime*3.86f);
                    ui.Border(at.x-halo,at.y-halo,2*halo,2*halo,Fade(Honey,.92f),2,halo);
                }
                float x = at.x-radius, y = at.y-radius;
                if (!point.Available) ui.Alpha = .51f;
                ui.Fill(x,y+2,2*radius,2*radius,Fade(Depth,.46f),radius);
                ui.Fill(x,y,2*radius,2*radius,Navy,radius);
                ui.Border(x,y,2*radius,2*radius,edge,selected || radius >= 14 ? 2 : 1,radius);
                ui.IconAt(PointIcon(point),at.x,at.y,radius*1.52f);
                ui.Alpha = 1;
            }
            foreach (var point in chart.Pins)
            {
                if (point == hot || point.Matches(waypoint)) continue;
                bool fade = hot != null && chart.Layer == ChartLayer.Resources && hot.Group != point.Group;
                ui.Alpha = fade ? .32f : 1;
                Symbol(point,PinRadius,false);
            }
            if (waypoint != null && !waypoint.Matches(hot)) Symbol(waypoint,19,true);
            if (hot != null) Symbol(hot,20,hot.Matches(waypoint));
            var here = At(hero.Position);
            here.x = Mathf.Clamp(here.x,paper.x+18,paper.xMax-18);
            here.y = Mathf.Clamp(here.y,paper.y+18,paper.yMax-18);
            ui.Fill(here.x-13,here.y-13,26,26,ShadeColor,13);
            ui.Border(here.x-12,here.y-12,24,24,Sea,2,12);
            ui.Bearing(here.x,here.y,hero.Yaw);
            if (hot == null) return;
            var focus = At(hot.Target);
            string extra = PointDetail(hot);
            string label = PointName(hot)+"   ·   "+(extra ?? $"{Metres(hot)} m");
            float width = Mathf.Min(318,ui.Width(label,16,true)+37);
            float cx = Mathf.Clamp(focus.x,paper.x+width*.5f+6,paper.xMax-width*.5f-6);
            float cy = focus.y-paper.y < 76 ? focus.y+31 : focus.y-67;
            ui.Fill(cx-width*.5f,cy,width,36,Navy,12);
            ui.Border(cx-width*.5f,cy,width,36,Edge,1,12);
            ui.Mid(cx-width*.5f+8,cy,width-16,36,label,16,Ivory,true);
        }
    }
}

using System.Globalization;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void Viewfinder()
        {
            if (showingAlbum) { AlbumPage(); return; }
            if (lens.Hidden) return;
            float w = ui.W, h = ui.H;
            ui.FromTop(0,0,w,125,Fade(Depth,.72f));
            ui.FromBottom(0,h-154,w,154,Fade(Depth,.78f));
            ui.IconAt(Emblem(level.Zone),54,47,41);
            ui.Left(88,19,435,32,NameOf(level.Zone),21,Ivory,true,true);
            string mode = level.Zone == Region.Home
                ? T($"{Hot(Bind.Track)}  天色    ·    ",$"{Hot(Bind.Track)}   Light    /    ")+(lens.Light == -1 ? T("当前","Current") : PeriodName(lens.Light))
                : T("拍照模式","Photo mode");
            ui.Left(88,51,431,25,mode,16,Pale,true,true);
            ui.Key(w-296,46,Hot(Bind.Album),28,27);
            ui.Left(w-270,24,95,44,T("相册","Album"),17,Ivory,true,true);
            ui.Key(w-144,46,"Esc",47,27);
            ui.Left(w-111,24,98,44,T("返回","Return"),17,Ivory,true,true);

            float left = 39, top = 94;
            float width = w-78, height = h-222;
            Color tick = Fade(Ivory,.84f);
            for (int i = 0; i < 4; i++)
            {
                bool right = i%2 == 1, bottom = i > 1;
                float x = left+(right ? width : 0), y = top+(bottom ? height : 0);
                ui.Fill(x-(right ? 32 : 0),y,34,2,tick);
                ui.Fill(x,y-(bottom ? 32 : 0),2,34,tick);
            }
            if (lens.Grid)
            {
                var ink = Fade(Ivory,.42f);
                for (int i = 1; i < 3; i++)
                {
                    ui.Fill(w*i/3,0,1,h,ink);
                    ui.Fill(0,h*i/3,w,1,ink);
                }
            }
            float bottomY = h-72;
            ui.Mid(ui.X-134,bottomY-48,268,24,T("视角   ","FOV   ")+Mathf.RoundToInt(lens.Fov)+"°",16,Pale,true,true);
            ui.Fill(ui.X-29,bottomY-15,58,58,Fade(Depth,.64f),29);
            ui.Border(ui.X-29,bottomY-15,58,58,Ivory,2,29);
            ui.Fill(ui.X-22,bottomY-8,44,44,Ivory,22);
            ui.IconAt(Icon.Star,ui.X,bottomY+14,28,SlateBlue);
            ui.Right(ui.X-280,bottomY-12,234,51,T("空格或左键","Space or LMB"),19,Ivory,true,true);
            ui.Left(ui.X+46,bottomY-12,180,51,T("拍照","Take photo"),19,Ivory,true,true);
            ui.Left(43,bottomY-23,359,35,T($"{MoveKeys}  移动     {Hot(Bind.Food)} / {Hot(Bind.Use)}  升降     Shift  加速",$"{MoveKeys}  Move     {Hot(Bind.Food)} / {Hot(Bind.Use)}  Height     Shift  Fast"),16,Ivory,true,true);
            ui.Left(43,bottomY+13,349,34,T($"鼠标  转向     滚轮  变焦     {Hot(Bind.Rotate)}  复位",$"Mouse  Look     Scroll  Zoom     {Hot(Bind.Rotate)}  Reset"),16,Ivory,true,true);
            ui.Right(w-397,bottomY-23,354,35,lens.Traveler
                ? T($"{Hot(Bind.View)}   隐藏旅人",$"{Hot(Bind.View)}   Hide traveler") : T($"{Hot(Bind.View)}   显示旅人",$"{Hot(Bind.View)}   Show traveler"),16,Ivory,true,true);
            ui.Right(w-397,bottomY+13,354,34,T($"{Hot(Bind.Tools)}   构图网格      {Hot(Bind.Assist)}   隐藏界面",$"{Hot(Bind.Tools)}   Grid      {Hot(Bind.Assist)}   Hide controls"),16,Ivory,true,true);
        }

        private void AlbumPage()
        {
            float w = ui.W, h = ui.H;
            ui.Fill(0,0,w,h,Navy);
            if (album.Image)
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),album.Image,ScaleMode.ScaleToFit,false);
            else
            {
                Postcards();
                string prompt = album.Count == 0 ? T("还没有照片","Your album is empty") :
                    T("这张照片无法读取","Unable to read this photo");
                ui.Mid(ui.X-412,ui.Y+114,824,56,prompt,27,Ivory,true);
                ui.Mid(ui.X-425,ui.Y+172,850,40,T($"按 {Hot(Bind.Album)} 返回取景，按空格拍照。",$"Press {Hot(Bind.Album)} to return to the viewfinder. Space takes a photo."),18,Pearl);
            }
            if (albumHidden && album.Image) return;
            ui.FromTop(0,0,w,133,Fade(Depth,.78f));
            ui.FromBottom(0,h-107,w,107,Fade(Depth,.8f));
            ui.Left(39,29,289,44,T("旅行相册","Travel album"),23,Ivory,true,true);
            if (album.Count > 0)
            {
                ui.IconAt(Emblem(album.Region),ui.X-124,45,37);
                ui.Left(ui.X-94,15,244,38,NameOf(album.Region),19,Pale,true,true);
                ui.Left(ui.X-94,50,244,26,album.Taken.ToString("yyyy-MM-dd    HH:mm:ss",CultureInfo.InvariantCulture),16,Pearl,true,true);
                ui.Mid(ui.X-137,h-73,274,54,$"‹      {album.Index+1}   /   {album.Count}      ›",22,Ivory,true,true);
            }
            ui.Right(w-364,24,327,44,T($"{Hot(Bind.Album)}  /  Esc    返回取景",$"{Hot(Bind.Album)}  /  Esc    Viewfinder"),17,Ivory,true,true);
            if (album.Count > 0)
                ui.Left(40,h-70,433,46,T($"方向键或滚轮    翻页      {Hot(Bind.Assist)}    隐藏界面",$"Arrows or scroll    Browse      {Hot(Bind.Assist)}    Hide controls"),16,Ivory,true,true);
            ui.Right(w-467,h-70,428,46,"LocalLow / ReGame / ReGame / Photos",15,Pearl,true,true);
        }

        private void Postcards()
        {
            ui.FromTop(0,0,ui.W,ui.H,C(0x1c5065,211));
            for (int i = 0; i < 56; i++)
            {
                float x = ui.W*((i*.618034f+.3f)%1);
                float y = ui.H*(.14f+.58f*((i*.3119f+.6f)%1));
                ui.IconAt(Icon.Star,x,y,5+3*(i%5),Fade(Pale,.27f+.20f*Mathf.Sin(i+worldTime*.91f)));
            }
            void Card(Icon view, float dx, float dy, float angle, float width)
            {
                float x = ui.X+dx, y = ui.Y+dy, h = width*9/16;
                var original = GUI.matrix;
                GUIUtility.RotateAroundPivot(angle,new Vector2(x*ui.Scale,y*ui.Scale));
                ui.Fill(x-width/2-19,y-h/2-6,width+38,h+60,Fade(Depth,.41f),8);
                ui.Fill(x-width/2-12,y-h/2-12,width+24,h+47,Ivory,5);
                ui.Illustration(view,x-width/2,y-h/2,width,h);
                ui.Diamond(x,y+h/2+16,6,C(0xcb9451));
                GUI.matrix = original;
            }
            Card(Icon.Daylight,-209,-51,-12,314);
            Card(Icon.Starlight,209,-51,12,314);
            Card(Icon.Sunset,0,-81,-2,370);
            ui.Rule(ui.X,ui.Y+93,127,Edge);
        }
    }
}

using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string PeriodName(int index) => index switch
        {
            0 => T("晴昼","Daylight"), 1 => T("黄昏","Sunset"), _ => T("星夜","Starlight")
        };

        private void RestMenu()
        {
            Dim();
            const float w = 804, h = 427;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,NameOf(Piece.Bed),T("安心小憩，醒来时恢复全部生命和魔力。","Rest to restore all health and mana."),Icon.Bed);
            CloseButton(x+w-69,y+26);
            for (int i = 0; i < 3; i++)
            {
                float left = x+35+i*250;
                float top = y+125;
                bool hot = ui.Area(left,top,234,204,new ActionKey(ActionId.RestAt,i));
                ui.Fill(left,top,234,204,hot ? Active : Glass,8);
                ui.Border(left,top,234,204,hot ? Honey : Divider,hot ? 2 : 1,8);
                ui.Illustration((Icon)((int)Icon.Daylight+i),left+6,top+6,222,125);
                ui.Mid(left+7,top+139,220,55,PeriodName(i),22,hot ? Honey : Ivory,true);
            }
            ui.Mid(x+31,y+353,w-62,44,T("天色只在本次游玩中改变。助手和资源仍按原来的速度生产与再生。",
                "Light changes for this session. Resting does not speed up helpers or regrowth."),16,Muted);
        }

        private void RelayMenu()
        {
            Dim();
            const float w = 866;
            float extension = (game.HelperCapacity-Rules.HelperLimit)*70;
            float h = 576+extension;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,NameOf(Piece.Relay),T("一次领取风栖岛上所有助手的产物。","Collect the output of every helper on Windrest."),Icon.Relay);
            CloseButton(x+w-69,y+26);
            float col = x+35, row = y+117;
            ui.Left(col+66,row,176,30,T("助手","Helper"),16,Muted);
            ui.Left(col+255,row,200,30,T("产物","Output"),16,Muted);
            ui.Right(col+462,row,143,30,T("库存 / 容量","Stock / capacity"),16,Muted);
            ui.Right(col+613,row,155,30,T("下一份","Next item"),16,Muted);
            int index = 0;
            foreach (var s in game.Buildings)
            {
                if (!Rules.Helper(s.Kind)) continue;
                float top = row+40+index*70;
                var product = Rules.Product(s.Kind);
                int cap = Rules.Capacity(s.Rank);
                bool full = s.Stored == cap;
                int interval = Rules.Interval(s.Rank);
                float elapsed = Mathf.Clamp(Now-s.Since,0,interval);
                ui.Fill(col,top,796,62,Glass,7);
                ui.IconAt(PartIcon(s.Kind),col+32,top+31,42);
                ui.Left(col+68,top,168,62,NameOf(s.Kind)+"  Lv. "+s.Rank,18,Ivory,true);
                ui.IconAt((Icon)product,col+271,top+31,34);
                ui.Left(col+299,top,143,62,NameOf(product),17,Pearl);
                ui.Right(col+448,top,157,62,$"{s.Stored} / {cap}",18,full ? Honey : Sea,true);
                ui.Right(col+616,top,153,62,full ? T("已满","Full") :
                    $"{Mathf.CeilToInt(interval-elapsed)} s",17,Pearl);
                index++;
            }
            if (index == 0)
            {
                ui.IconAt(Icon.Forester,ui.X,row+118,88);
                ui.Mid(col,row+179,796,49,T("先在岛上放置一台助手","Place your first helper on this island."),20,Pearl);
            }
            var state = game.CanCollectAll(station.Id,out int amount);
            y += extension;
            ui.Fill(col,y+452,796,1,Divider);
            string message = state == Result.TooFull ? T("材料仍在助手处。腾出背包空间，或单独领取。",
                "Stock is safe. Make room or collect from one helper.") :
                T($"已部署 {index} / {game.HelperCapacity}    ·    可领取 {amount} 份",
                    $"{index} / {game.HelperCapacity} deployed    ·    {amount} items ready");
            ui.Left(col+7,y+481,472,56,message,17,state == Result.TooFull ? Sunset : Pearl);
            ui.Button(col+500,y+481,289,56,T("全部领取","Collect all"),ActionId.CollectAll,true,Icon.Bag,state == Result.Ok);
        }
    }
}

using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string Inscription(Stamp stamp) => stamp switch
        {
            Stamp.Hearth => T("第一场雨来的时候，整座岛只有一块地方是干的。刚好够摆一张床。",
                "When the first rain came, there was one dry spot on the whole island. Just enough room for a bed."),
            Stamp.Helpers => T("清晨，木箱里传来轻轻的一声响。昨晚交代的小事，它还记得。",
                "At dawn there was a small clink in the bin. It remembered the job you gave it last night."),
            Stamp.Skills => T("枫林里，树桩的年轮、矿石的纹路和剑刃的缺口，都记得你的手。",
                "The rings of a stump, the grain of a stone, the nicks in a blade. All bear the mark of your hands."),
            Stamp.Journey => T("黄铜罗盘，背面刻着一行小字。风总能找到回家的路。",
                "A brass compass with a line engraved on the back. The wind always finds its way home."),
            Stamp.Chimes => T("小满睡着时，两条尾巴还在打拍子。数到第八声，又从头开始。",
                "Even in sleep, Pip taps out a tune with two tails. Eight notes, then back to the beginning."),
            Stamp.Festival => T("钟楼上的指针走过七点。那天晚上，港口的星星是从水面升起来的。",
                "The clock struck seven. That evening the stars above the harbor rose from the water."),
            Stamp.Courier => T("帆布下缝了一截旧信封。字迹早就褪了，邮戳还在。",
                "A piece of an old envelope is sewn into the sail. The ink has faded. The postmark remains."),
            Stamp.Beacon => T("夜里从很远的岛望去，风栖岛也成了天上的一颗星。",
                "Seen from a distant island at night, Windrest has become a star of its own."),
            Stamp.Freight => T("货舱的夹层里有一张收据，背面画着岛上的风车。",
                "Tucked behind the cargo is a receipt. Someone has sketched your windmill on the back."),
            Stamp.Forge => T("锻炉已经冷了。把剑放到耳边，还能听见星核的心跳。",
                "The forge is cold. Hold the blade to your ear and you can still hear the star heart beating."),
            Stamp.Treasures => T("这三枚饰品放在一起时，连玻璃柜都微微发亮。",
                "Set the three relics side by side and even the glass begins to glow."),
            _ => T("王冠的缺口恰好朝东。太阳升起时，第一束光从那里穿过。",
                "A notch in the crown faces east. The first ray of morning shines straight through.")
        };

        private void GalleryMenu()
        {
            if (page == Page.Exhibit) { ExhibitMenu(); return; }
            ui.FromTop(0,0,ui.W,136,Fade(Depth,.67f));
            ui.FromBottom(0,ui.H-96,ui.W,96,Fade(Depth,.79f));
            ui.IconAt(Icon.Mill,54,52,49);
            ui.Left(94,26,282,44,GalleryTitle,25,Ivory,true,true);
            ui.Left(95,69,430,27,T("馆藏   ","Keepsakes   ")+$"{gallery.Count} / {Passport.All.Count}",17,Pale,true,true);
            ui.Fill(ui.X-4,ui.Y-4,8,8,Fade(Depth,.76f),4);
            ui.Fill(ui.X-2,ui.Y-2,4,4,Snow,2);
            if (nearStamp is Stamp stamp)
                Prompt(StampName(stamp),game.Progress(stamp).Earned ? T("鉴赏","Inspect") : T("查看条件","How to earn"),Hot(Bind.Use),StampIcon(stamp));
            else if (nearExit) Prompt(NameOf(Region.Home),T("回到岛上","Leave"),Hot(Bind.Use),Icon.Home);
            ui.Mid(30,ui.H-64,ui.W-60,45,T($"{MoveKeys}  漫步      {Hot(Bind.Use)}  查看藏品      {Hot(Bind.View)}  视角      F2  拍照      {Hot(Bind.Assist)}  隐藏界面      Esc  离开",
                $"{MoveKeys}  Move      {Hot(Bind.Use)}  Inspect      {Hot(Bind.View)}  View      F2  Photo      {Hot(Bind.Assist)}  Hide      Esc  Leave"),18,Ivory,true,true);
        }

        private void ExhibitMenu()
        {
            var stamp = gallery.Selection;
            var p = game.Progress(stamp);
            const float w = 412, h = 584;
            float x = ui.W-w-32, y = ui.Y-h/2;
            ui.FromRight(ui.W-537,0,537,ui.H,Fade(Depth,.52f));
            ui.Sheet(x,y,w,h);
            ui.Left(x+26,y+19,w-120,42,GalleryTitle,19,Pale,true);
            CloseButton(x+w-68,y+20);
            ui.Fill(x+26,y+78,w-52,1,Divider);
            Seal(stamp,x+71,y+142,42,p.Earned);
            ui.Left(x+135,y+100,w-154,48,StampName(stamp),27,Ivory,true);
            ui.Left(x+135,y+146,w-157,30,p.Earned ? T("已收藏","Collected") :
                T("进度   ","Progress   ")+$"{p.Current} / {p.Required}",17,p.Earned ? Sea : Honey,true);
            ui.Para(x+29,y+215,w-58,119,p.Earned ? Inscription(stamp) : StampHint(stamp),18,Pearl);
            ui.Fill(x+27,y+338,w-54,1,Divider);
            ui.Left(x+28,y+355,w-56,38,T("印章条件","Stamp requirement"),17,Pale,true);
            ui.Para(x+29,y+400,w-58,71,StampTask(stamp),19,Ivory);
            ui.Button(x+26,y+498,121,53,T("上一件","Previous"),new ActionKey(ActionId.BrowseExhibit,(int)stamp-1));
            ui.Mid(x+148,y+498,w-296,53,$"{(int)stamp+1:00}   /   {Passport.All.Count}",17,Sea,true);
            ui.Button(x+w-147,y+498,121,53,T("下一件","Next"),new ActionKey(ActionId.BrowseExhibit,(int)stamp+1));
            ui.FromBottom(0,ui.H-109,ui.W,109,Fade(Depth,.83f));
            ui.Mid(12,ui.H-70,ui.W-24,54,T($"拖动或 {Hot(Bind.Left)} {Hot(Bind.Right)}  旋转      滚轮  换展品      {Hot(Bind.Rotate)}  复位      F2  拍照      {Hot(Bind.Assist)}  隐藏界面      {Hot(Bind.Use)}  返回",
                $"Drag or {Hot(Bind.Left)} {Hot(Bind.Right)}  Rotate      Wheel  Browse      {Hot(Bind.Rotate)}  Reset      F2  Photo      {Hot(Bind.Assist)}  Hide      {Hot(Bind.Use)}  Back"),17,Ivory,true,true);
        }
    }
}

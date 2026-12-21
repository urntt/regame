using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string AttackName(Pattern type) => type switch
        {
            Pattern.Pounce => T("猛扑","Pounce"),
            Pattern.Orb => T("晶火弹","Chime bolt"),
            Pattern.Quake => T("震地","Quake"),
            Pattern.Rush => T("冲锋","Rush"),
            Pattern.Shards => T("碎晶齐射","Shard volley"),
            Pattern.Cleave => T("裂空斩","Star cleave"),
            Pattern.Stars => T("落星","Falling stars"),
            Pattern.Spiral => T("星环","Nova"),
            _ => T("陨星风暴","Starstorm")
        };

        private void BattleHud()
        {
            float intensity = redFlash*1.7f + (hp < game.MaxHealth*.32f ? .14f+.07f*Mathf.Sin(worldTime*5) : 0);
            if (intensity > 0)
            {
                Color border = Fade(C(0xdf2524),intensity);
                ui.FromLeft(0,0,131,ui.H,border);
                ui.FromRight(ui.W-131,0,131,ui.H,border);
                ui.FromTop(0,0,ui.W,102,border);
                ui.FromBottom(0,ui.H-102,ui.W,102,border);
            }
            if (foodSeconds > 0)
            {
                ui.IconAt(Icon.Mana,173,120,17,Sea);
                ui.Left(188,104,151,32,T("回魔  ","Regen   ") + Mathf.CeilToInt(foodSeconds)+"s",15,Sea,true,true);
            }
            if (whiteFlash > 0)
            {
                float d = 5+whiteFlash*9;
                for (int i = -1; i <= 1; i+=2)
                for (int j = -1; j <= 1; j+=2)
                    ui.Line(ui.X+i*d,ui.Y+j*d,ui.X+i*(d+7),ui.Y+j*(d+7),Ivory,2.5f);
            }
            if (encounter == null) return;
            if (life.Riposte > 0)
            {
                ui.Fill(29,147,249,52,ShadeColor,8);
                ui.IconAt(Icon.Sword,54,170,34);
                ui.Left(79,151,189,32,T($"左键反击   +{Combat.RiposteBonus}%", $"LMB Riposte   +{Combat.RiposteBonus}%"),17,Honey,true);
                ui.Bar(42,184,222,7,life.Riposte/Combat.RiposteWindow,Honey);
            }
            if (encounter.Boss is { Alive: true, Aggressive: true } boss) BossBar(boss);
            if (encounter.Vault && !encounter.Won)
            {
                string status = encounter.Wave switch
                {
                    0 => T("向前走入祭坛，开始试炼","Walk onto the altar to begin"),
                    3 => T("终章    ·    星冕之下","Final trial    ·    The fallen star"),
                    _ => encounter.Intermission > 0 ? T("下一波即将到来","Next wave incoming") :
                        T($"试炼 {encounter.Wave} / 2    ·    剩余 {encounter.Remaining}",
                            $"Wave {encounter.Wave} / 2    ·    {encounter.Remaining} left")
                };
                float x = ui.W-368;
                ui.FromRight(x,24,368,66,ShadeColor);
                ui.Right(x+14,32,324,49,status,19,Pale,true,true);
                if (encounter.Wave == 0) Marker(V(0,1.15f,-9),Honey);
            }
            Enemy danger = encounter.WarningAt(hero.Position);
            foreach (var e in encounter.Enemies)
            {
                if (!e.Alive) continue;
                bool large = e.Kind == Beast.Guard || e.Kind == Beast.Warden;
                float distance = (e.Center-hero.Head).magnitude;
                if ((!encounter.Vault && distance > 18) || distance < .14f) continue;
                if (large && e.Aggressive)
                {
                    Vector3 d = eyes.WorldToViewportPoint(e.Center);
                    if (d.z < 0 || d.x < 0 || d.x > 1)
                        Marker(e.Center,Sunset);
                    continue;
                }
                var head = e.Position+Y(e.Height+.28f);
                Vector3 s = eyes.WorldToViewportPoint(head);
                if (s.z < .13f || s.x < -.035f || s.x > 1.035f || !Sight.Visible(eyes.transform.position,head,null))
                {
                    if (encounter.Vault && e.Aggressive && s.z <= 0)
                    {
                        float side = Vector3.Dot(e.Position-hero.Head,eyes.transform.right)>0 ? 1 : -1;
                        ui.IconAt(Icon.Waypoint,ui.X+side*(ui.X-32),ui.Y,24,Sunset);
                    }
                    continue;
                }
                float x = s.x*ui.W, y = Mathf.Clamp(ui.H*(1-s.y)-14,166,ui.H-188);
                if (x < 71 || x > ui.W-71) continue;
                float width = Mathf.Lerp(137,96,distance/18);
                ui.Fill(x-width*.5f-6,y-33,width+12,42,ShadeColor,7);
                ui.Mid(x-width*.5f,y-32,width,25,NameOf(e.Kind),15,e.Charging ? Sunset : Ivory,true);
                ui.Bar(x-width*.5f,y-4,width,9,(float)e.Health/e.Spec.Health,C(0xfa6454));
                if (e.Charging) ui.Bar(x-width*.5f,y+7,width,5,e.Charge,Honey);
            }
            if (danger != null)
            {
                var p = danger.Move;
                bool inArea = danger.Covers(hero.Position);
                float y = ui.H-167;
                ui.Fill(ui.X-151,y,302,48,C(0x3d171e,229),8);
                ui.Border(ui.X-151,y,302,48,C(0xff8259,214),1,8);
                ui.Mid(ui.X-143,y+1,286,35,AttackName(p) + "    ·    " +
                    (inArea ? T("C  闪避","C   Dodge") : T("侧移躲避","Sidestep")),18,Sunset,true);
                ui.Bar(ui.X-135,y+35,270,7,danger.Charge,Honey);
            }
        }

        private float foodSeconds => life.FoodBuff;

        private void BossBar(Enemy boss)
        {
            float x = ui.X-226;
            ui.Fill(x,78,452,70,ShadeColor,10);
            ui.Border(x,78,452,70,Edge,1,10);
            ui.IconAt(Icon.Star,x+22,100,22,boss.Angry ? Sunset : Honey);
            string title = NameOf(boss.Kind) + (boss.Angry ? T("   ·   狂怒","   ·   Enraged") : "");
            ui.Left(x+41,84,290,30,title,18,boss.Angry ? Sunset : Pale,true);
            ui.Right(x+306,84,125,30,$"{boss.Health} / {boss.Spec.Health}",15,Ivory,true);
            ui.Bar(x+20,118,412,14,(float)boss.Health/boss.Spec.Health,boss.Angry ? C(0xff4a51) : C(0xdb687f));
            if (boss.Charging)
            {
                ui.Fill(ui.X-118,151,236,35,ShadeColor,17);
                ui.Mid(ui.X-104,151,208,35,AttackName(boss.Move),16,Sunset,true);
            }
        }

        private void ResultScreen()
        {
            bool win = page == Page.Victory;
            Dim(.61f);
            float w = 603, h = win ? 508 : 433, x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            ui.IconAt(Icon.Crest,ui.X,y+79,123,win ? Honey : Pearl);
            ui.Mid(x+30,y+143,w-60,56,win ? T("群星为你而鸣","The stars sing for you") :
                fell ? T("坠入云海","Lost in the clouds") : T("冒险暂歇","A moment to recover"),32,Ivory,true);
            ui.Rule(ui.X,y+212,213,Edge);
            if (win)
            {
                int clears = game.Defeated(Beast.Warden);
                Relic reward = Adventure.DropForClear(clears);
                ui.Mid(x+30,y+228,w-60,37,T($"星坠神殿   ·   第 {clears} 次通关",$"Starfall Vault    /    Clear {clears}"),18,Sea,true);
                ui.IconAt(Icon.Heart,x+136,y+309,54);
                ui.Left(x+176,y+283,205,52,NameOf(Item.Heart)+"  ×1",18,Pale,true);
                if (clears <= 3)
                {
                    ui.IconAt((Icon)((int)Icon.Falcon+(int)reward-1),x+336,y+309,54);
                    ui.Left(x+371,y+283,191,52,NameOf(reward),18,Pale,true);
                }
                else ui.Left(x+324,y+283,222,52,T("饰品已集齐","Relic set complete"),18,Pale,true);
                ui.Mid(x+31,y+352,w-62,36,clears == 1 ? T("已佩戴隼羽。带星核回家，开启破晓锻造。","Falcon plume equipped. Forge dawn gear at home.") :
                    T("战利品已收入背包，可继续挑战。","Loot secured. The vault awaits your return."),16,Pearl);
            }
            else
            {
                ui.Mid(x+31,y+235,w-62,32,T("物品、金币、装备与成长已全部保留。","All items, coins, equipment and progress are safe."),18,Sea,true);
                ui.Mid(x+28,y+276,w-56,32,fell ? T("在岛边闪避时留意身后的落差。","Watch the edge when dodging.") :
                    T("躲开红色警示，在敌人收招时反击。","Evade red warnings and counter while the enemy recovers."),16,Pearl);
            }
            bool repeat = win || level.Zone == Region.Vault;
            ui.Button(repeat ? x+54 : ui.X-132,y+h-91,repeat ? 237 : 264,53,T("返回风栖岛","Return home"),ActionId.Respawn,true);
            if (repeat) ui.Button(x+311,y+h-91,237,53,T("再次挑战","Challenge again"),ActionId.Retry);
        }
    }
}

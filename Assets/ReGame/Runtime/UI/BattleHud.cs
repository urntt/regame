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
            Pattern.Sunburst => T("裂光","Sunburst"),
            Pattern.Corona => T("日冕","Corona"),
            Pattern.Scald => T("沸海吐息","Scald"),
            Pattern.Backwash => T("回流","Backwash"),
            Pattern.Maelstrom => T("三重涡旋","Maelstrom"),
            _ => T("陨星风暴","Starstorm")
        };

        private readonly System.Collections.Generic.List<Rect> nameplates = new System.Collections.Generic.List<Rect>(12);

        // Prefer the space directly above each creature. A narrow stack is easier to read than overlapping bars.
        private bool PlaceNameplate(float x, ref float y, float width)
        {
            for (int i = 0; i < 5; i++)
            {
                int rows = i%2 == 0 ? i/2 : -(i+1)/2;
                float anchor = y+rows*51;
                if (anchor < 164 || anchor > ui.H-189) continue;
                var rect = new Rect(x-width*.5f-9,anchor-35,width+18,50);
                bool overlaps = false;
                foreach (var other in nameplates)
                    if (other.Overlaps(rect)) { overlaps = true; break; }
                if (overlaps) continue;
                y = anchor;
                nameplates.Add(rect);
                return true;
            }
            return false;
        }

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
                ui.FromRight(x,19,368,76,ShadeColor);
                ui.Right(x+20,24,318,35,status,18,Pale,true,true);
                bool hard = level.Eclipse;
                string mode = hard ? T("星蚀试炼","Eclipse") : T("普通","Normal");
                string clock = encounter.Wave == 0 ? T("尚未开始","Ready") : VaultTime(encounter.Finish.Time);
                ui.Right(x+24,58,314,29,mode+"    ·    "+clock,16,hard ? Sunset : Sea,true,true);
                if (encounter.Wave == 0 && waypoint == null) Marker(V(0,1.15f,-9),Honey);
            }
            nameplates.Clear();
            Enemy danger = encounter.WarningAt(hero.Position);
            foreach (var e in encounter.Enemies)
            {
                if (!e.Alive) continue;
                bool large = e == encounter.Boss;
                float distance = (e.Center-hero.Head).magnitude;
                if ((!e.Arena && distance > 18) || distance < .14f) continue;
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
                    if (e.Arena && e.Aggressive && s.z <= 0)
                    {
                        float side = Vector3.Dot(e.Position-hero.Head,eyes.transform.right)>0 ? 1 : -1;
                        ui.IconAt(Icon.Waypoint,ui.X+side*(ui.X-32),ui.Y,24,Sunset);
                    }
                    continue;
                }
                float x = s.x*ui.W, y = Mathf.Clamp(ui.H*(1-s.y)-14,166,ui.H-188);
                if (x < 71 || x > ui.W-71) continue;
                float width = Mathf.Lerp(137,96,distance/18);
                if (!PlaceNameplate(x,ref y,width)) continue;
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
                string response = p switch
                {
                    Pattern.Corona or Pattern.Backwash => T("贴近首领","Close in"),
                    Pattern.Sunburst or Pattern.Maelstrom or Pattern.Scald => T("横移到空隙","Find a gap"),
                    _ => inArea ? T($"{Hot(Bind.Dodge)}  闪避",$"{Hot(Bind.Dodge)}   Dodge") : T("侧移躲避","Sidestep")
                };
                ui.Mid(ui.X-143,y+1,286,35,AttackName(p)+"    ·    "+response,18,Sunset,true);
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
            string title = (boss.Kind == Beast.Warden && level.Eclipse ? T("蚀日守望者","Eclipse Warden") :
                NameOf(boss.Kind)) + (boss.Angry ? T("   ·   狂怒","   ·   Enraged") : "");
            ui.Left(x+41,84,290,30,title,18,boss.Angry ? Sunset : Pale,true);
            ui.Right(x+306,84,125,30,$"{boss.Health} / {boss.Spec.Health}",15,Ivory,true);
            ui.Bar(x+20,118,412,14,(float)boss.Health/boss.Spec.Health,boss.Angry ? C(0xff4a51) : C(0xdb687f));
            if (boss.Charging)
            {
                bool safe = Combat.IsPolar(boss.Move) && !boss.Covers(hero.Position);
                ui.Fill(ui.X-118,151,236,35,ShadeColor,17);
                ui.Mid(ui.X-104,151,208,35,AttackName(boss.Move)+(safe ? T("   ·   安全区","   ·   Safe") : ""),
                    16,safe ? Sea : Sunset,true);
            }
        }

        private void ResultScreen()
        {
            bool win = page == Page.Victory;
            Dim(.61f);
            float w = 603, h = win ? 572 : 433, x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            ui.IconAt(level.Forge != null ? Icon.Leviathan : win && level.Eclipse ? Icon.Eclipse : Icon.Crest,ui.X,y+79,123,
                win ? level.Eclipse ? Color.white : Honey : Pearl);
            ui.Mid(x+30,y+143,w-60,56,win && level.Forge != null ? T("深潮归于平静","The tide falls still") :
                win ? T("群星为你而鸣","The stars sing for you") :
                fell ? T("坠入云海","Lost in the clouds") : T("冒险暂歇","A moment to recover"),32,Ivory,true);
            ui.Rule(ui.X,y+212,213,Edge);
            if (win && level.Forge != null) TideRewards(x,y,w);
            else if (win)
            {
                VaultRewards(x,y,w);
            }
            else
            {
                ui.Mid(x+31,y+235,w-62,32,T("物品、金币、装备与成长已全部保留。","All items, coins, equipment and progress are safe."),18,Sea,true);
                ui.Mid(x+28,y+276,w-56,32,fell ? T("在岛边闪避时留意身后的落差。","Watch the edge when dodging.") :
                    T("躲开红色警示，在敌人收招时反击。","Evade red warnings and counter while the enemy recovers."),16,Pearl);
            }
            bool repeat = win || level.Zone is Region.Vault or Region.Tideforge;
            ui.Button(repeat ? x+54 : ui.X-132,y+h-91,repeat ? 237 : 264,53,T("返回风栖岛","Return home"),ActionId.Respawn,true);
            if (repeat) ui.Button(x+311,y+h-91,237,53,T("再次挑战","Challenge again"),ActionId.Retry);
        }

        private void VaultRewards(float x, float y, float width)
        {
            VaultFinish finish = encounter.Finish;
            int all = game.Defeated(Beast.Warden);
            int clears = game.Clears(finish.Eclipse);
            bool ring = finish.Eclipse && clears == 1;
            bool relic = all <= 3;
            string mode = finish.Eclipse ? T("星蚀试炼","Eclipse") : T("星坠神殿","Starfall Vault");
            ui.Mid(x+28,y+224,width-56,36,mode+T($"   ·   第 {clears} 次通关",$"    /    Clear {clears}"),19,Sea,true);
            string best = personalBest ? T("个人新纪录","Personal best!") :
                T("最快   ","Best   ")+VaultTime(game.BestTime(finish.Eclipse));
            ui.Mid(x+25,y+264,width-50,38,VaultTime(finish.Time)+"    ·    "+best,20,Honey,true);
            int count = 1 + (ring ? 1 : 0) + (relic ? 1 : 0);
            float cx = ui.X-86*(count-1);
            void Reward(Icon icon, string title)
            {
                ui.IconAt(icon,cx,y+345,60);
                ui.Mid(cx-84,y+378,168,31,title,17,Ivory,true);
                cx += 172;
            }
            Reward(Icon.Heart,NameOf(Item.Heart)+"  ×"+finish.Hearts);
            if (relic)
            {
                Relic item = Adventure.DropForClear(all);
                Reward((Icon)((int)Icon.Falcon+(int)item-1),NameOf(item));
            }
            if (ring) Reward(Icon.Eclipse,NameOf(Relic.Eclipse));
            string note = all == 1 ? T("已佩戴隼羽。航图现已开放星蚀试炼和潮汐铸炉。","Falcon plume equipped. Eclipse and Tideforge unlocked.") :
                ring ? T("在背包佩戴蚀日指环，反击时恢复生命。","Equip the Eclipse ring to heal on ripostes.") :
                T("战利品已收入背包，可继续挑战。","Loot secured. The vault awaits your return.");
            ui.Mid(x+23,y+417,width-46,36,note,16,Pearl);
        }
    }
}

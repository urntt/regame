using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void Hud()
        {
            ui.FromTop(0,0,ui.W,128,Fade(Depth,.47f));
            ui.FromBottom(0,ui.H-112,ui.W,112,Fade(Depth,.37f));
            Vitals();
            Compass();
            if (building) BuildingHud();
            else
            {
                if (waypoint?.Available == true && encounter?.Fighting != true) WaypointQuest();
                else if (level.Forge != null) TideHud();
                else if (level.Zone != Region.Vault)
                {
                    if (guidingSong) SongQuest();
                    else Quest();
                }
                Quickbar();
                if (NeedsFirstSteps) FirstSteps();
                BattleHud();
            }
            DrawNotices();
            fx.DrawNumbers(ui,encounter?.Boss is { Alive: true, Aggressive: true } ? 207 : 107);
            ExplorationLabels();
            if (level.Keepers.Count > 0) KeeperLabels();
            if (level.Merchant) MerchantLabel();
            if (chime != null)
                Prompt(BellName(chime.Id),game.HasChime(chime.Id) ? T("再听一次","Play again") :
                    T("鸣响","Ring")+"  "+SongProgress,Hot(Bind.Use),Icon.Chime);
            else if (atBeacon && !building) Prompt(BeaconName,T("航运簿","Logbook"),Hot(Bind.Use),Icon.Lighthouse);
            else if (atMill && !building) Prompt(GalleryTitle,T("进入","Enter"),Hot(Bind.Use),Icon.Mill);
            else if (forgeDoor.HasValue) Prompt(ChamberName(forgeDoor.Value),T("查看路线","Check route"),Hot(Bind.Use),ChamberIcon(forgeDoor.Value));
            else if (atSchool) Prompt(Courier,T("选择航线","Choose a course"),Hot(Bind.Use),Icon.Wings);
            else if (keeper != null) Prompt(KeeperName(keeper.Site),LanternHour,Hot(Bind.Use),Icon.Clock);
            else if (atNavigator) Prompt(T("弥拉","Mira"),T("云鳐的归航曲","Song of the cloud rays"),Hot(Bind.Use),Icon.Ray);
            else if (site != null)
                Prompt(NameOf(site.Kind),T("按住采集","Hold to gather"),Hot(Bind.Use),(Icon)site.Kind,1-(float)site.Remaining/site.Hits);
            else if (atGate) Prompt(atPier ? T("飞艇码头","Airship pier") : T("风门","Waygate"),
                T("打开航图","Open map"),Hot(Bind.Use),Icon.Map);
            else if (atMerchant) Prompt(T("罗茜","Rosie"),T("交易","Trade"),Hot(Bind.Use),Icon.Coin);
            else if (fixture != null) FacilityPrompt(fixture);
            ui.Fill(ui.X-3.8f,ui.Y-3.8f,7.6f,7.6f,Fade(Depth,.66f),4);
            ui.Fill(ui.X-2.3f,ui.Y-2.3f,4.6f,4.6f,Snow,3);
            if (bannerTime > 0 && !building && !(encounter?.Fighting ?? false))
            {
                ui.Alpha = Mathf.Clamp01(Mathf.Min(bannerTime * 1.8f,(3.2f-bannerTime)*4));
                float y = ui.H*.20f;
                ui.FromRight(ui.X-230,y,230,88,ShadeColor);
                ui.FromLeft(ui.X,y,230,88,ShadeColor);
                ui.Mid(ui.X-210,y+4,420,52,NameOf(level.Zone),33,Ivory,true,true);
                ui.Rule(ui.X,y+69,160,Honey);
                ui.Alpha = 1;
            }
        }

        private bool NeedsFirstSteps => prefs.Hints && level.Zone == Region.Home && !building &&
            !tracking.HasValue && !guidingSong && !atGate && !atMill && site == null && chime == null && fixture == null &&
            game.Collected(Item.Wood) == 0 && game.Collected(Item.Stone) == 0 && worldClock < 24 &&
            !(hasWalked && hasLooked) && alertTime <= 0 && !profiles.Failed;

        private void FirstSteps()
        {
            float y = ui.H-183;
            ui.Alpha = Mathf.Clamp01(Mathf.Min(worldClock,24-worldClock)*3);
            ui.Fill(ui.X-185,y,370,53,ShadeColor,10);
            ui.Border(ui.X-185,y,370,53,Divider,1,10);
            void Action(float left, string key, string action, bool done)
            {
                if (done) ui.IconAt(Icon.Check,left+33,y+26,23,Sea);
                else ui.Key(left+33,y+27,key,65,28);
                ui.Left(left+78,y,81,53,action,16,done ? Sea : Ivory,true);
            }
            Action(ui.X-168,MoveKeys,T("移动","Move"),hasWalked);
            ui.Fill(ui.X-9,y+14,1,25,Divider);
            Action(ui.X+12,T("鼠标","Mouse"),T("转动视角","Look"),hasLooked);
            ui.Alpha = 1;
        }

        private void MerchantLabel()
        {
            if (atMerchant) return;
            Vector3 head = level.Merchant.position+Y(2.44f);
            Vector3 s = eyes.WorldToViewportPoint(head);
            if (s.z < .1f || s.x < .06f || s.x > .94f || s.y < .19f || s.y > .8f ||
                !Sight.Visible(eyes.transform.position,level.MerchantTarget,level.Merchant))
            {
                if (waypoint == null && prefs.Hints && !guidingSong &&
                    (game.CurrentGoal == Goal.Trade || ActivePlan?.Need == SupplyNeed.Coins))
                    Marker(head,Honey);
                return;
            }
            float x = s.x*ui.W, y = (1-s.y)*ui.H;
            ui.Fill(x-84,y-27,168,35,ShadeColor,15);
            ui.IconAt(Icon.Coin,x-62,y-9,23);
            ui.Mid(x-49,y-27,125,35,T("罗茜  ·  杂货","Rosie   ·   Shop"),16,Pale,true);
            ui.Diamond(x,y+15,5,Honey);
        }

        private void Prompt(string title, string hint, string key, Icon icon, float progress = -1)
        {
            float w = Mathf.Max(224,ui.Width(title,18,true)+ui.Width(hint,16)+115);
            float x = ui.X-w/2, y = ui.Y+72;
            ui.Fill(x,y,w,47,ShadeColor,10);
            ui.Border(x,y,w,47,Edge,1,10);
            ui.IconAt(icon,x+26,y+23,33);
            ui.Left(x+51,y,ui.Width(title,18,true)+3,47,title,18,Ivory,true);
            float end = x+w-18;
            float width = ui.Width(hint,16);
            ui.Key(end-width-25,y+23,key,28,26,true);
            ui.Right(end-width-1,y,width+2,47,hint,16,Pearl);
            if (progress >= 0)
                ui.Bar(x+10,y+53,w-20,8,progress,Honey);
        }

        private void Vitals()
        {
            float x = 34, y = 28;
            ui.FromLeft(0,0,414,140,C(0x081927,112));
            ui.Fill(x-7,y-4,64,64,ShadeColor,32);
            ui.Border(x-7,y-4,64,64,Edge,2,32);
            ui.IconAt(Icon.Crest,x+25,y+26,54,Pale);
            int levelNo = game.Skill(Profession.Combat);
            ui.Fill(x+9,y+47,32,22,Navy,10);
            ui.Border(x+9,y+47,32,22,Edge,1,10);
            ui.Mid(x+9,y+47,32,22,levelNo.ToString(),15,Honey,true);
            void Gauge(float dy, float w, Icon icon, float value, int total, Color color)
            {
                float left = x+83;
                ui.IconAt(icon,left-15,y+dy+8,17,color);
                ui.Bar(left,y+dy,w,15,value/total,color,Fade(Depth,.88f));
                ui.Left(left+w+7,y+dy-5,105,24,$"{(int)value} / {total}",14,Ivory,true,true);
            }
            Gauge(2,179,Icon.Life,hp,game.MaxHealth,C(0xff6d65));
            Gauge(23,155,Icon.Mana,mana,Rules.MaxMana,C(0x68c9ff));
            Gauge(44,132,Icon.Bolt,hero.Stamina,100,C(0x82ecbd));
            ui.IconAt(Icon.Coin,x+14,y+92,24);
            ui.Left(x+32,y+78,125,28,game.Coins.ToString(),17,Pale,true,true);
            if (level.School && prefs.Hints)
            {
                ui.Fill(x+129,y+76,177,34,ShadeColor,16);
                ui.Key(x+153,y+93,Hot(Bind.Style));
                ui.IconAt(Icon.Wings,x+188,y+93,26,Honey);
                ui.Left(x+207,y+76,95,34,Courier,15,Ivory,true);
            }
        }

        private void Compass()
        {
            float cx = ui.X;
            ui.Mid(cx-180,8,360,28,NameOf(level.Zone),18,Ivory,true,true);
            ui.FromRight(cx-188,58,188,1,Fade(Ivory,.92f));
            ui.FromLeft(cx,58,188,1,Fade(Ivory,.92f));
            for (int i = 0; i < 24; i++)
            {
                float delta = Mathf.DeltaAngle(hero.Yaw,i*15);
                if (Mathf.Abs(delta) > 68) continue;
                float x = cx+delta*2.63f;
                if (i % 6 == 0)
                    ui.Mid(x-13,36,26,21,"NESW".Substring(i/6,1),14,i == 0 ? Honey : Ivory,true,true);
                else ui.Fill(x,53,1,5,Fade(Ivory,.76f));
            }
            ui.Diamond(cx,60,4,Honey);
        }

        private void Quickbar()
        {
            float y = ui.H-63;
            void Slot(float tx, Icon icon, string key, bool active = false, string count = null)
            {
                float top = y-30-(active ? 5 : 0), cx = ui.X+tx;
                ui.Fill(cx-30,top,60,60,active ? C(0x254946,240) : ShadeColor,8);
                ui.Border(cx-30,top,60,60,active ? Honey : Fade(Pearl,.58f),active ? 2 : 1,8);
                if (active) ui.IconAt(Icon.Star,cx,top-6,15,Honey);
                ui.IconAt(icon,cx,top+29,42);
                ui.Fill(cx-14,top+49,28,21,Navy,6);
                ui.Mid(cx-13,top+49,26,21,key,13,active ? Honey : Pearl,true);
                if (count != null) ui.Right(cx+4,top+33,23,23,count,15,Ivory,true,true);
            }
            Slot(-181,GearIcon(Gear.Blade,game.Blade),"1",tool == Tool.Sword);
            Slot(-114,Icon.Axe,"2",tool == Tool.Axe);
            Slot(-47,Icon.Pick,"3",tool == Tool.Pick);
            Slot(40,(Icon)QuickFood,Hot(Bind.Food),false,game.Bag(QuickFood).ToString());
            if (eatTimer > 0) ui.Bar(ui.X+14,y+12,52,6,1-eatTimer/Combat.FoodCooldown,Sea);
            Slot(107,TechniqueIcon,En ? "RMB" : "右键");
            if (life.SkillDelay > 0 || mana < life.ManaCost)
            {
                ui.Fill(ui.X+78,y-29,58,47,ShadeColor,6);
                ui.Mid(ui.X+80,y-29,54,47,life.SkillDelay > 0 ? life.SkillDelay.ToString("0.0") :
                    T("缺蓝","MP"),18,life.SkillDelay > 0 ? Ivory : Ice,true);
            }
            if (game.DragonUnlocked && level.Zone != Region.Home)
                Slot(194,game.Technique == Technique.DragonBreath ? Icon.Burst : Icon.Breath,Hot(Bind.Technique));
            else Slot(194,Icon.Bench,Hot(Bind.Build));
            if (!prefs.Hints) return;
            ui.Key(48,y-12,"Tab",45);
            ui.Left(81,y-28,124,32,T("背包","Inventory"),16,Ivory,true,true);
            ui.Key(48,y+23,$"{Hot(Bind.Map)} / {Hot(Bind.Atlas)}",48);
            ui.Left(81,y+7,153,32,level.Forge != null ? T("航图 / 铸炉路线","Chart / Tideforge") :
                T("航图 / 本岛地图","Chart / Island map"),16,Ivory,true,true);
            ui.Key(ui.W-154,y-12,Hot(Bind.View));
            ui.Left(ui.W-130,y-28,116,32,T("切换视角","Camera"),16,Ivory,true,true);
            ui.Key(ui.W-154,y+23,"F1",32);
            ui.Left(ui.W-130,y+7,116,32,T("旅行手册","Field guide"),16,Ivory,true,true);
        }
    }
}

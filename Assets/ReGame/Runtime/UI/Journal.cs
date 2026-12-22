using System;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private int journalTab;
        private Item picked;
        private Goal reading;

        private void OpenJournal(int tab)
        {
            journalTab = tab;
            reading = game.CurrentGoal;
            if (tab == 4) readingBell = guidingSong ? wantedBell : NextBell(level.Zone) ?? readingBell;
            Go(Page.Journal);
        }

        private void Equip(Gear part, int tier)
        {
            Result result = game.Equip(part,tier);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            OutfitChanged();
        }

        private void Wear(Relic relic)
        {
            Result result = game.Wear(relic);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            OutfitChanged();
        }

        private void OutfitChanged()
        {
            life.ClampHealth();
            hero.Dress(game.Coat,game.Sail);
            hero.Equip(tool,game.Blade);
            if (page == Page.Fitting) hero.Display(false);
            else hero.Pose(0);
            profiles.Flush(Now);
        }

        private void Money(float right, float y)
        {
            string amount = game.Coins.ToString();
            float w = ui.Width(amount,19,true);
            ui.IconAt(Icon.Coin,right-w-23,y,28);
            ui.Right(right-w-4,y-20,w+6,40,amount,19,Honey,true);
        }

        private void Journal()
        {
            const float w = 1050, h = 677;
            float x = ui.X-w/2, y = ui.Y-h/2;
            Dim();
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("旅人手记","Traveler’s journal"),T("数字键 1–6 切换分页   ·   Tab 收起","1–6   Switch tabs     /     Tab   Close"),Icon.Book);
            if (journalTab == 1) FittingButton(x+w-387,y+26);
            if (journalTab == 1 && game.DragonUnlocked)
                ui.Button(x+w-612,y+26,207,42,$"{Hot(Bind.Technique)}   "+TechniqueName,ActionId.ChangeArt,false,TechniqueIcon);
            Money(x+w-107,y+46);
            CloseButton(x+w-69,y+26);
            for (int i = 0; i < 6; i++)
            {
                float tx = x+29+i*166.2f;
                string caption = (i+1) + "   " + (i switch
                {
                    0 => T("背包","Inventory"), 1 => T("装备","Equipment"),
                    2 => T("技能与收集","Skills & finds"), 3 => T("旅程","Journey"), 4 => T("风铃","Wind chimes"),
                    _ => T("旅行印章","Passport")
                });
                bool hot = ui.Area(tx,y+104,161,46,new ActionKey(ActionId.Tab,i));
                bool selected = i == journalTab;
                ui.Fill(tx,y+104,161,46,selected ? Active : hot ? Hover : Glass,6);
                if (selected) ui.Fill(tx+16,y+148,129,2,Honey);
                ui.Mid(tx+5,y+104,151,46,caption,17,selected ? Honey : hot ? Snow : Pearl,selected);
            }
            float content = y+174;
            switch (journalTab)
            {
                case 0: ItemsPage(x+34,content); break;
                case 1: EquipmentPage(x+34,content); break;
                case 2: SkillsPage(x+34,content); break;
                case 3: JourneyPage(x+34,content); break;
                case 4: SongPage(x+34,content); break;
                case 5: PassportPage(x+34,content); break;
            }
        }

        private void Stats(float x, float y, float w)
        {
            void Pair(int i, string title, string amount, Color color)
            {
                float left = x + (w/4)*i;
                ui.Mid(left,y,w/4,27,title,15,Muted);
                ui.Mid(left,y+29,w/4,34,amount,21,color,true);
                if (i > 0) ui.Fill(left,y+7,1,47,Divider);
            }
            Pair(0,T("攻击","Attack"),game.Attack.ToString(),Pale);
            Pair(1,T("减伤","Armor"),game.Defense+"%",Ice);
            Pair(2,T("暴击率","Critical chance"),game.CritPercent+"%",Sea);
            Pair(3,T("生命","Health"),$"{hp}/{game.MaxHealth}",Sunset);
        }

        private void ItemsPage(float x, float y)
        {
            ui.Left(x,y,380,32,T("随身物品","Backpack"),20,Pale,true);
            ui.Right(x+355,y,181,32,T("图标下方为持有数量","Amounts on hand"),14,Muted);
            for (int i = 0; i < Rules.Items.Count; i++)
            {
                var item = (Item)i;
                int count = game.Bag(item);
                float px = x+i%4*137, py = y+48+i/4*146;
                bool hot = ui.Area(px,py,126,135,new ActionKey(ActionId.Item,i));
                ui.Fill(px,py,126,135,hot ? Hover : picked == item ? Active : Glass,8);
                ui.Border(px,py,126,135,picked == item ? Honey : Divider,picked == item ? 2 : 1,8);
                ui.IconAt((Icon)i,px+63,py+42,61,Fade(Color.white,count > 0 ? 1 : .42f));
                ui.Mid(px+6,py+75,114,25,NameOf(item),16,count > 0 ? Ivory : Muted,true);
                ui.Mid(px+8,py+102,110,25,count.ToString(),17,count > 0 ? Honey : Muted,true);
            }
            ui.Fill(x,y+355,537,1,Divider);
            Stats(x,y+376,537);
            float ax = x+564;
            ui.Fill(ax,y+1,414,454,Glass,9);
            ui.IconAt((Icon)picked,ax+74,y+72,93);
            ui.Left(ax+144,y+30,242,48,NameOf(picked),25,Ivory,true);
            ui.Left(ax+144,y+78,243,32,T("持有  ","Held  ") + game.Bag(picked) + "  /  " + Rules.Stack,16,Muted);
            ui.Fill(ax+24,y+135,366,1,Divider);
            ui.Para(ax+28,y+158,356,104,ItemNotes(picked),18,Pearl);
            ui.Left(ax+28,y+270,198,32,T("累计收集","Gathered"),16,Muted);
            ui.Right(ax+242,y+270,144,32,picked == Item.Tonic ? "—" : game.Collected(picked).ToString(),18,Sea,true);
            ui.Left(ax+28,y+306,198,32,T("仓库数量","In storage"),16,Muted);
            ui.Right(ax+242,y+306,144,32,game.InChest(picked).ToString(),18,Ivory,true);
            if (picked == Item.Berry || picked == Item.Tonic)
                ui.Button(ax+28,y+373,356,53,T("使用","Consume"),new ActionKey(ActionId.Eat,(int)picked),true,Icon.None,
                    hp < game.MaxHealth && game.Bag(picked) > 0 && eatTimer <= 0);
            else
            {
                ui.Fill(ax+24,y+363,366,1,Divider);
                ui.Left(ax+28,y+383,243,43,T("商人收购价","Sell price"),16,Muted);
                ui.IconAt(Icon.Coin,ax+317,y+403,28);
                ui.Right(ax+334,y+383,52,43,Rules.Value(picked,false).ToString(),19,Honey,true);
            }
        }

        private string ItemNotes(Item item) => item switch
        {
            Item.Wood => T("在风栖岛和鸣晶林地砍伐树木。用于拼装家园、制作工具和升级助手。",
                "Fell trees on Windrest or in the Wilds. Used to build your home, craft equipment and upgrade helpers."),
            Item.Stone => T("从灰色岩石中开采。坚实的地基、工作台和助手都需要青石。",
                "Quarry gray boulders. Foundations, workbenches and helpers all need stone."),
            Item.Iron => T("从鸣晶林地的橙色矿脉获得。赤铁装备与生产助手的主要材料。",
                "Mine orange veins in the Wilds. Used in iron gear and production helpers."),
            Item.Crystal => T("在林地深处寻找紫色晶簇。这些会发光的晶体能强化装备与助手。",
                "Look deeper in the Wilds for glowing purple clusters. Upgrade your gear and helpers."),
            Item.Amber => T("击败苔团兽、晶灯灵或遗迹守卫获得。用它将灵力注入锻造的装备。",
                "Dropped by Mosslings, Glimmers and Stonewatch. Infuse your equipment with its magic."),
            Item.Heart => T("星冕守望者留下的碎片。用来锻造破晓装备、建星核台或点亮归航灯塔。商人无法供应。",
                "A fragment of the Astral Warden. Forge dawn gear, build a star relay or light your beacon. Unavailable in shops."),
            Item.Berry => T($"采摘灌木或让花圃助手种植。恢复 {Rules.BerryHeal} 点生命并暂时加快回魔。两颗可以酿成一瓶药剂。",
                $"Restores {Rules.BerryHeal} HP and speeds mana recovery. Gather from bushes or a gardener. Brew two into a tonic."),
            _ => T($"在工作台酿造，恢复 {Rules.TonicHeal} 点生命并暂时加快魔力回复。受重伤时 {Hot(Bind.Food)} 优先使用药剂。",
                $"Brew at a bench. Restores {Rules.TonicHeal} HP and speeds up mana recovery. {Hot(Bind.Food)} favors a tonic for large wounds.")
        };

        private void EquipmentPage(float x, float y)
        {
            for (int g = 0; g < 2; g++)
            {
                Gear slot = (Gear)g;
                int equipped = g == 0 ? game.Blade : game.Coat;
                float col = x + 340*g;
                ui.Left(col,y,305,33,g == 0 ? T("武器","Weapon") : T("护甲","Armor"),20,Pale,true);
                for (int tier = 0; tier <= Rules.MaxTier; tier++)
                {
                    float row = y+42+82*tier;
                    bool owned = game.Owned(slot) >= tier;
                    bool selected = tier == equipped;
                    bool hot = ui.Area(col,row,325,73,new ActionKey(ActionId.Gear,g*10+tier),owned && !selected);
                    ui.Fill(col,row,325,73,hot ? Hover : selected ? Active : Glass,8);
                    if (selected) ui.Border(col,row,325,73,Edge,1,8);
                    ui.IconAt(GearIcon(slot,tier),col+36,row+36,46,Fade(Color.white,owned ? 1 : .5f));
                    ui.Left(col+75,row+8,200,29,NameOf(slot,tier),18,owned ? Ivory : Muted,true);
                    string stat = g == 0 ? T("攻击  ","Power  ") + Rules.WeaponPower(tier) +
                        T($"    暴击 +{EquipmentStats.BladeCrit(tier)}%",$"    Crit +{EquipmentStats.BladeCrit(tier)}%") :
                        T("减伤  ","Armor  ") + Rules.Protection(tier) + $"%    +{EquipmentStats.CoatHealth(tier)} HP";
                    ui.Left(col+75,row+37,213,27,stat,15,owned ? Sea : Muted);
                    if (selected || !owned) ui.IconAt(selected ? Icon.Check : Icon.Lock,col+298,row+36,22,owned ? Honey : Faint);
                }
            }
            ui.Left(x+684,y,284,33,T("神殿饰品","Vault relics"),20,Pale,true);
            for (int i = 0; i < (int)Relic.Eclipse; i++)
            {
                Relic relic = (Relic)(i+1);
                float row = y+42+82*i, col = x+680;
                bool owned = game.Has(relic);
                bool selected = game.Equipped == relic;
                bool hot = ui.Area(col,row,298,73,new ActionKey(ActionId.Relic,selected ? 0 : i+1),owned);
                ui.Fill(col,row,298,73,hot ? Hover : selected ? Active : Glass,8);
                ui.IconAt((Icon)((int)Icon.Falcon+i),col+36,row+36,48,Fade(Color.white,owned ? 1 : .38f));
                ui.Left(col+76,row+7,166,31,NameOf(relic),18,owned ? Ivory : Muted,true);
                string hint = !owned && relic == Relic.Eclipse ? T("首次通关星蚀试炼","Clear Eclipse mode") : RelicPower(relic);
                ui.Left(col+76,row+37,192,26,hint,15,owned ? Pearl : Muted);
                if (selected || !owned) ui.IconAt(owned ? Icon.Check : Icon.Lock,col+270,row+36,22,owned ? Honey : Faint);
            }
            ui.Mid(x+676,y+361,301,19,T("点击佩戴，再次点击取下。","Click a relic to wear or remove it."),14,Pearl);
            ui.Fill(x,y+380,980,1,Divider);
            Stats(x,y+394,980);
        }

        private string RelicPower(Relic r) => r switch
        {
            Relic.Falcon => T("攻击 +","Attack +")+Combat.FalconPower,
            Relic.Turtle => T("生命上限 +","Max HP +")+Combat.TurtleHealth,
            Relic.Eclipse => T($"反击恢复 {Combat.EclipseHeal} 生命",$"Riposte heals {Combat.EclipseHeal} HP"),
            _ => T("魔力恢复加快","Faster mana recovery")
        };

        private void SkillsPage(float x, float y)
        {
            for (int i = 0; i < 3; i++)
            {
                Profession skill = (Profession)i;
                int lv = game.Skill(skill), xp = game.Xp(skill);
                int next = Rules.SkillXp(lv+1), basis = Rules.SkillXp(lv);
                float col = x+330*i;
                ui.Fill(col,y,319,171,Glass,9);
                ui.IconAt(i == 0 ? Icon.Axe : i == 1 ? Icon.Pick : Icon.Sword,col+39,y+39,42);
                ui.Left(col+74,y+15,145,43,NameOf(skill),20,Ivory,true);
                ui.Right(col+222,y+18,77,37,"Lv. " + lv,19,Honey,true);
                ui.Bar(col+18,y+73,282,10,next == basis ? 1 : (float)(xp-basis)/(next-basis),Sea);
                ui.Right(col+16,y+89,285,23,lv == Rules.MaxSkill ? "MAX" : $"{xp} / {next} XP",15,Muted);
                string note = i == 2 ? T($"攻击 +{EquipmentStats.TrainingPower(lv)}    生命 +{EquipmentStats.TrainingHealth(lv)}",
                    $"+{EquipmentStats.TrainingPower(lv)} ATK     +{EquipmentStats.TrainingHealth(lv)} HP") :
                    T($"每次产量 +{(lv-1)/3}   ·   等级越高越快",$"+{(lv-1)/3} yield   ·   Faster harvesting");
                ui.Mid(col+10,y+120,299,34,note,16,Pearl);
            }
            ui.Left(x,y+194,360,36,T("收集与图纸","Collections & blueprints"),20,Pale,true);
            ui.Right(x+318,y+194,660,36,T("主动采集、战利品和助手产物计入收集，交易不计入。",
                "Gathering, loot and helpers count. Shop purchases do not."),15,Muted);
            int cell = 0;
            foreach (var item in Rules.Items)
            {
                if (item == Item.Tonic) continue;
                int total = game.Collected(item);
                float col = x+cell%2*497, row = y+237+cell/2*56;
                ui.Fill(col,row,482,50,Glass,6);
                ui.IconAt((Icon)item,col+33,row+25,37);
                ui.Left(col+69,row,116,50,NameOf(item),17,Ivory,true);
                ui.Right(col+184,row,64,50,total.ToString(),19,Sea,true);
                ui.Right(col+257,row,203,50,NextUnlock(item),15,Pearl);
                cell++;
            }
            int helpers = 0, output = 0;
            foreach (var machine in game.Buildings)
            {
                if (!Rules.Helper(machine.Kind)) continue;
                helpers++;
                output += machine.Stored;
            }
            ui.Fill(x+497,y+405,482,50,Glass,6);
            ui.IconAt(Icon.Gardener,x+530,y+430,37);
            ui.Left(x+566,y+405,180,50,T("助手","Helpers")+$"   {helpers} / {game.HelperCapacity}",17,Ivory,true);
            ui.Right(x+744,y+405,213,50,helpers == 0 ? T($"{Hot(Bind.Build)} 建造   ·   {Hot(Bind.Tools)} 切换家居",$"{Hot(Bind.Build)} Build   ·   {Hot(Bind.Tools)} Furnishings") :
                T($"回岛可领 {output} 份",$"{output} items ready at home"),15,output > 0 ? Honey : Pearl);
        }

        private string NextUnlock(Item item)
        {
            int total = game.Collected(item), threshold = int.MaxValue;
            string next = null;
            void Check(Cost cost, string name)
            {
                if (cost.Item != item || cost.Count <= total || cost.Count >= threshold) return;
                next = name;
                threshold = cost.Count;
            }
            foreach (var p in Rules.Pieces) Check(Rules.Unlock(p),NameOf(p));
            foreach (var recipe in Rules.Recipes) Check(Rules.Plan(recipe).Discovery,NameOf(recipe));
            if (next != null) return threshold+"   ·   "+next;
            if (item == Item.Amber || item == Item.Stone) return T("通用材料","Material");
            return T("图纸已解锁","Unlocked");
        }

        private void JourneyPage(float x, float y)
        {
            for (Goal g = 0; g <= Goal.Beyond; g++)
            {
                float sy = y+(int)g*35.6f;
                bool current = g == game.CurrentGoal;
                bool hot = ui.Area(x,sy,337,33,new ActionKey(ActionId.Track,(int)g));
                ui.Fill(x,sy,337,33,hot ? Hover : g == reading ? Active : Glass,5);
                bool done = game.Done(g);
                if (done || current) ui.IconAt(done ? Icon.Check : Icon.Star,x+23,sy+16,19,done ? Sea : Honey);
                else ui.Diamond(x+23,sy+16,3,Faint);
                ui.Left(x+49,sy,252,33,GoalName(g),16,current ? Honey : done ? Pearl : Muted,current);
                if (reading == g) ui.IconAt(Icon.Chevron,x+315,sy+16,16,Pale);
            }
            float col = x+361;
            ui.Fill(col,y,617,458,Glass,9);
            ui.Left(col+31,y+26,407,45,GoalName(reading),26,Ivory,true);
            if (reading != Goal.Beyond)
            {
                ui.IconAt(Icon.Coin,col+512,y+49,29);
                ui.Left(col+534,y+27,70,44,"+"+Rules.GoalCoins(reading),18,Honey,true);
            }
            ui.Left(col+31,y+88,550,32,Objective(reading),19,Pale,true);
            ui.Fill(col+31,y+140,553,1,Divider);
            ui.Para(col+31,y+169,549,154,GuideFor(reading),19,Pearl);
            if (reading == Goal.Beyond)
            {
                ui.Button(col+31,y+336,553,51,T("打开旅行印章册","Open passport")+$"    {game.Stamps} / {Passport.All.Count}",
                    new ActionKey(ActionId.Tab,5),true,Icon.Book);
                ui.Left(col+31,y+398,548,34,T("每得一枚印章，风车藏馆就会多一件展品。",
                    "Each stamp adds a keepsake to your windmill."),15,Muted);
                return;
            }
            ui.Left(col+31,y+344,549,41,game.Done(reading) ? T("已完成，奖励已到账","Completed. Reward received.") :
                reading == game.CurrentGoal ? ShortHint(reading) : T("可提前完成","You can complete this early."),17,Sea,true);
            ui.Left(col+31,y+398,548,34,T("目标仅作指引，完成时自动领取奖励。","Explore freely. Milestone rewards are automatic."),15,Muted);
        }
    }
}

using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private struct Toast
        {
            public string Text;
            public float Age;
            public Icon Icon;
            public Color Tint;
        }

        private readonly List<Toast> notices = new List<Toast>(6);

        private void Notice(Icon icon, string text, Color color)
        {
            if (notices.Count == 5) notices.RemoveAt(0);
            notices.Add(new Toast { Icon = icon, Text = text, Tint = color });
        }

        private void AgeNotices(float dt)
        {
            if (page != Page.Play) return;
            for (int i = notices.Count-1; i >= 0; i--)
            {
                var entry = notices[i];
                entry.Age += dt;
                if (entry.Age > 4.2f) notices.RemoveAt(i);
                else notices[i] = entry;
            }
        }

        private void DrawNotices()
        {
            for (int i = 0; i < notices.Count; i++)
            {
                var t = notices[notices.Count-i-1];
                float x = 25 - 100 * (1 - Mathf.SmoothStep(0,1,t.Age/.2f));
                float y = ui.H-189-i*43;
                ui.Alpha = Mathf.Clamp01((4.2f-t.Age)*1.7f);
                ui.FromLeft(x-22,y,359,39,ShadeColor,true);
                ui.IconAt(t.Icon,x+15,y+20,28);
                ui.Left(x+39,y,246,39,t.Text,17,t.Tint,true,true);
            }
            ui.Alpha = 1;
        }

        private string GoalName(Goal goal) => goal switch
        {
            Goal.Gather => T("初到风栖岛","First landing"),
            Goal.Bench => T("造物之始","A place to work"),
            Goal.Roof => T("一方屋檐","Under one roof"),
            Goal.Harbor => T("晚霞之约","The port at dusk"),
            Goal.Ore => T("林间寻铁","Veins of iron"),
            Goal.Battle => T("初露锋芒","First hunt"),
            Goal.Helper => T("工坊新伙伴","A helping hand"),
            Goal.Forge => T("炉火初燃","At the forge"),
            Goal.Elite => T("神殿的钥匙","Key to the vault"),
            Goal.Vault => T("星冕之下","The fallen star"),
            Goal.Collect => T("家园的收获","Homegrown"),
            Goal.Trade => T("第一笔生意","Open for business"),
            _ => T("风起之处","Beyond the horizon")
        };

        private string Progress(Item item, int target) =>
            NameOf(item) + $" {Mathf.Min(game.Collected(item),target)}/{target}";

        private Region Suggested(Goal goal) => goal switch
        {
            Goal.Harbor or Goal.Trade => Region.Harbor,
            Goal.Ore or Goal.Elite or Goal.Battle => Region.Wilds,
            Goal.Vault => Region.Vault,
            Goal.Beyond => level.Zone == Region.Home && game.Beacon == BeaconStage.Lit ? Region.Vault : Region.Home,
            _ => Region.Home
        };

        private string Objective(Goal goal) => goal switch
        {
            Goal.Gather => Progress(Item.Wood,Rules.WoodGoal)+"     "+Progress(Item.Stone,Rules.StoneGoal),
            Goal.Bench => T("在家园放置一座工作台","Install a workbench at home"),
            Goal.Roof => T("放下地基、墙或门，再盖屋顶","Add a floor, wall and roof"),
            Goal.Harbor => T("乘风前往晚霞港","Travel to Emberport"),
            Goal.Ore => T("在林地收集   ","Find in the Wilds   ") + Progress(Item.Iron,Rules.OreGoal),
            Goal.Battle => T("击败一只林地生物","Defeat a creature in the Wilds"),
            Goal.Helper => T("放置一台生产助手","Build a production helper"),
            Goal.Forge => T("在工作台制作武器或护甲","Forge a weapon or armor"),
            Goal.Elite => T("击败林地北方的遗迹守卫","Defeat Stonewatch in the north"),
            Goal.Vault => T("战胜星坠神殿的守望者","Defeat the Astral Warden"),
            Goal.Collect => T("回家领取一次助手产物","Collect from a helper at home"),
            Goal.Trade => T("与晚霞港的商人交易","Trade with the port merchant"),
            _ when game.NextRepair is BeaconOrder order => T("归航灯塔   ·   ","Lighthouse   ·   ")+OrderName(order),
            _ when !game.Has(Relic.Sparrow) => T($"收集神殿饰品   {game.Defeated(Beast.Warden)} / 3",
                $"Vault relics   {game.Defeated(Beast.Warden)} / 3"),
            _ when !game.Has(Relic.Eclipse) => T("通过星蚀试炼，赢取蚀日指环","Clear Eclipse to earn the ring"),
            _ when game.Owned(Gear.Blade) < Rules.MaxTier || game.Owned(Gear.Coat) < Rules.MaxTier =>
                T("锻造破晓之锋和破晓圣铠","Forge Dawnbreaker and Dawnplate"),
            _ => T($"神殿通关 {game.Defeated(Beast.Warden)} 次   ·   自由探索",
                $"Vault clears   {game.Defeated(Beast.Warden)}   ·   Free roam")
        };

        private string ShortHint(Goal goal)
        {
            if (goal == game.CurrentGoal && PlanTarget.Suggest(game) is PlanTarget target) return PlanningHint(target.Next(game));
            if (goal != Goal.Beyond && level.Zone != Suggested(goal)) return ToIsland(Suggested(goal));
            return goal switch
            {
                Goal.Gather => T("走近树木或岩石，按住左键","Approach a tree or rock and hold LMB"),
                Goal.Bench => T($"{Hot(Bind.Build)}   建造模式    ·    6   工作台",$"{Hot(Bind.Build)}   Build mode    ·    6   Workbench"),
                Goal.Roof => CabinHint,
                Goal.Ore => T("橙色矿脉    ·    按住左键","Hold LMB on the orange veins"),
                Goal.Battle => T("左键攻击    ·    右键释放风刃","LMB   Strike    ·    RMB   Windburst"),
                Goal.Helper => T($"{Hot(Bind.Build)}   建造    ·    8、9 选择助手",$"{Hot(Bind.Build)}   Build    ·    8 or 9   Helpers"),
                Goal.Forge => T($"靠近工作台按 {Hot(Bind.Use)}，灵珀来自怪物",$"{Hot(Bind.Use)} at a bench   ·   Creatures drop amber"),
                Goal.Elite => T($"避开红色区域    ·    {Hot(Bind.Dodge)} 闪避",$"Avoid red areas    ·    {Hot(Bind.Dodge)}   Dodge"),
                Goal.Vault => T($"{Hot(Bind.Dodge)}   闪避    ·    {Hot(Bind.Food)}   恢复",$"{Hot(Bind.Dodge)}   Dodge    ·    {Hot(Bind.Food)}   Heal"),
                Goal.Collect => T($"靠近助手按 {Hot(Bind.Use)} 查看产量",$"{Hot(Bind.Use)}   Inspect a helper"),
                Goal.Trade => T($"与摊位前的商人按 {Hot(Bind.Use)} 交谈",$"{Hot(Bind.Use)}   Visit the market stall"),
                Goal.Beyond when game.NextRepair.HasValue => level.Zone == Region.Home ?
                    T($"过西北吊桥，靠近航运簿按 {Hot(Bind.Use)}",$"Cross the NW bridge. {Hot(Bind.Use)} at the logbook") : ToIsland(Region.Home),
                Goal.Beyond when !game.Has(Relic.Sparrow) => T("重返神殿可获得下一枚饰品","Replay the vault for your next relic"),
                Goal.Beyond when !game.Has(Relic.Eclipse) => T($"{Hot(Bind.Map)}   神殿    ·    选择星蚀试炼",$"{Hot(Bind.Map)}   Vault    ·    Select Eclipse"),
                Goal.Beyond => T($"在工作台按 {Hot(Bind.Track)} 追踪制作材料",$"{Hot(Bind.Track)}   Track a recipe at a workbench"),
                _ => T($"{Hot(Bind.Journey)}   查看旅程",$"{Hot(Bind.Journey)}   View your journey")
            };
        }

        private string GuideFor(Goal goal) => goal switch
        {
            Goal.Gather => T($"左边的枫树和右边的青石都是好起点。走近后对准树干或岩石，按住左键或 {Hot(Bind.Use)}。会自动换上工具。走远些，留给树木和矿石一点时间重新生长。",
                $"Walk up to the maple on your left or the rocks on your right. Aim and hold LMB or {Hot(Bind.Use)}. Your tool changes automatically. Step away to let resources grow back."),
            Goal.Bench => T($"在风栖岛按 {Hot(Bind.Build)}，数字键 6 选择工作台。瞄准中央小路两边的空地，左键放下。绿色轮廓表示可建造。把工作台放在户外也可以。",
                $"Press {Hot(Bind.Build)} at home and choose 6. Aim at a clear plot beside the path. A green outline means you can click to build. A workbench works outdoors too."),
            Goal.Roof => T($"按 {Hot(Bind.Build)} 再按 {Hot(Bind.Assist)} 打开小屋图纸。按 {Hot(Bind.Rotate)} 旋转入口，左键逐件放置，缺料时按 {Hot(Bind.Track)} 追踪。也可用 1 铺地基，2 立墙或 3 安门，4 盖屋顶。长按 {Hot(Bind.Remove)} 拆除。",
                $"Press {Hot(Bind.Build)}, then {Hot(Bind.Assist)} for a cabin plan. {Hot(Bind.Rotate)} turns the door. Click for each piece. {Hot(Bind.Track)} tracks supplies. Or build freely with 1 for a floor, 2 or 3 for a wall or door, and 4 for a roof. Hold {Hot(Bind.Remove)} to dismantle."),
            Goal.Harbor => T($"{Hot(Bind.Map)} 打开航图，也可以走到蓝色风门前按 {Hot(Bind.Use)}。选择晚霞港，点击启航。商人罗茜在广场的红色顶篷旁。建议先带上红莓再出城。",
                $"Use {Hot(Bind.Map)} or press {Hot(Bind.Use)} near a waygate. Select Emberport and set sail. Look for Rosie’s striped canopy in the square. Pack some sunberries for the next trip."),
            Goal.Ore => T("在鸣晶林地入口两侧找到橙色矿石。主动开采会增加采矿经验和收集进度。商店买来的矿石能用作材料，无法解锁图纸。",
                "In the Chiming Wilds, look for orange veins beside the entrance. Mine them to earn skill XP and unlock blueprints. Bought ore only counts as materials."),
            Goal.Battle => T($"先找绿色苔团兽。按住左键攻击，右键释放范围风刃。红圈即将命中时按 {Hot(Bind.Dodge)}，闪避成功后用左键反击。击败生物能取得灵珀。",
                $"Hold LMB to strike a green Mossling. RMB casts Windburst. Dodge with {Hot(Bind.Dodge)} just before impact, then land a stronger hit with LMB. Creatures drop amber."),
            Goal.Helper => T($"回岛建造时，8 和 9 是伐木、采矿助手。按 {Hot(Bind.Tools)} 切到家居栏还可用 3 选花圃助手。它们在离线期间生产。按 {Hot(Bind.Use)} 领取和升级。",
                $"Build a forester (8), driller (9) or gardener ({Hot(Bind.Tools)} then 3) at home. They work while you’re away. Use {Hot(Bind.Use)} to collect and upgrade."),
            Goal.Forge => T($"在工作台前按 {Hot(Bind.Use)}。赤铁剑能显著提升伤害，赤铁胸甲则让你承受更多攻击。两种装备都需要灵珀，材料不足时可去晚霞港补货。",
                $"Use {Hot(Bind.Use)} near your bench. The iron blade increases damage, while iron mail helps you survive. Both use amber. Emberport sells extra materials."),
            Goal.Elite => T("遗迹守卫在鸣晶林地北部。建议先备好赤铁装备与药剂。等它抬手后离开红色预警，趁它停顿时用风刃反击。击败它可以永久开启神殿。",
                "Look for Stonewatch in the north. Take iron gear and tonics. Evade its telegraphed attacks, then counter with Windburst. A win permanently opens the vault."),
            Goal.Vault => T("从航图进入星坠神殿。先清理守卫，再挑战星冕守望者。观察地面的红圈和飞行的法球，留好一次闪避。失败后可以重新挑战。",
                "Fly to Starfall Vault. Clear the defenders before confronting the Warden. Watch for danger rings and flying orbs. Keep a dodge in reserve. You can retry after a defeat."),
            Goal.Collect => T($"回岛靠近助手按 {Hot(Bind.Use)}。领取后能继续生产，满仓会暂停。升级可同时提高产量和容量。产物会计入收集进度。",
                $"Use {Hot(Bind.Use)} by a helper at home. Collect to keep it working. A full bin pauses production. Upgrades improve speed and capacity. Output counts for collections."),
            Goal.Trade => T("与晚霞港的罗茜交谈。卖出多余木石或灵珀可以为助手升级筹钱。想打造破晓装备的话，记得留好星核。",
                "Trade with Rosie in Emberport. Sell extra supplies to fund your next upgrade. Keep some star hearts if you want to forge dawn equipment."),
            _ => T("过风栖岛西北的吊桥，修复归航灯塔，开通货运。把星核留给灯塔，或锻造破晓装备去挑战星蚀试炼。重返神殿可收齐三枚饰品。",
                "Cross the northwest bridge on Windrest to restore the lighthouse and ship cargo. Save a heart for its lens or forge dawn gear for the Eclipse trial. Replay the vault to collect all three relics.")
        };

        private void Quest()
        {
            Goal goal = game.CurrentGoal;
            var supply = ActivePlan;
            bool pinned = tracking.HasValue;
            bool guidance = prefs.Hints || pinned;
            float w = 332, x = ui.W-w-22, y = 27;
            Color accent = pinned ? Sea : Honey;
            float height = guidance ? 111 : 81;
            ui.Fill(x-2,y-9,w+3,height,C(0x091d2e,171),9);
            ui.Fill(x-2,y+3,3,height-24,accent,2);
            ui.IconAt(pinned ? Icon.Waypoint : Icon.Star,x+23,y+15,24,accent);
            ui.Left(x+43,y,w-(pinned ? 137 : 90),30,pinned ? Label(tracking.Value) : GoalName(goal),20,accent,true,true);
            ui.Key(x+w-(pinned ? 77 : 25),y+15,pinned ? Hot(Bind.Track) : Hot(Bind.Journey));
            if (pinned) ui.Right(x+w-55,y,43,30,T("取消","Unpin"),14,Pearl);
            string details = supply.HasValue && (pinned || supply.Value.Need != SupplyNeed.None)
                ? NeedText(supply.Value) : Objective(goal);
            ui.Left(x+18,y+34,w-30,29,details,17,Ivory,true,true);
            if (!guidance) return;
            string hint = supply.HasValue ? PlanningHint(supply.Value) : ShortHint(goal);
            ui.Left(x+18,y+65,w-30,25,hint,15,Pearl,false,true);
            if (encounter?.Fighting ?? false) return;
            Vector3 target = default;
            Icon resource = Icon.None;
            if (supply.HasValue) target = SupplyPoint(supply.Value) ?? default;
            else if (goal == Goal.Beyond && game.NextRepair.HasValue)
            {
                target = BeaconMarker();
                resource = Icon.Lighthouse;
            }
            else if (goal == Goal.Gather && level.Zone == Region.Home)
            {
                Item needed = game.Collected(Item.Wood) < Rules.WoodGoal ? Item.Wood : Item.Stone;
                target = level.Nearest(needed,hero.Position)?.Target ?? default;
                resource = (Icon)needed;
            }
            else if (goal == Goal.Ore && level.Zone == Region.Wilds)
            {
                target = level.Nearest(Item.Iron,hero.Position)?.Target ?? default;
                resource = Icon.Iron;
            }
            else if (goal == Goal.Battle && level.Zone == Region.Wilds)
                target = encounter.Nearest(hero.Position,Beast.Moss)?.Center ?? default;
            else if (goal == Goal.Elite && level.Zone == Region.Wilds)
                target = encounter.Boss.Center;
            else if (goal == Goal.Forge && level.Zone == Region.Home)
                target = level.Find(Piece.Bench)?.Position ?? default;
            else if (goal == Goal.Collect && level.Zone == Region.Home)
                target = (level.Find(Piece.Driller) ?? level.Find(Piece.Forester) ?? level.Find(Piece.Gardener))?.Position ?? default;
            else if (Suggested(goal) != level.Zone && goal != Goal.Beyond) target = level.Gate + Y(2.5f);
            if (supply is SupplyPlan route && route.Need is SupplyNeed.Material or SupplyNeed.Discovery &&
                SupplyRegion(route) == level.Zone) resource = (Icon)route.Required.Item;
            if (target != default && (target-hero.Head).magnitude > 3.6f) Marker(target,accent,resource);
        }

        private void Marker(Vector3 position, Color tint, Icon icon = Icon.None)
        {
            Vector3 screen = eyes.WorldToViewportPoint(position);
            float dist = (position-hero.Head).magnitude;
            float x = screen.x*ui.W, y = (1-screen.y)*ui.H;
            bool side = x < 55 || x > ui.W-55 || screen.z < 0;
            if (side)
            {
                int direction = Vector3.Dot(position-hero.Head,eyes.transform.right) < 0 ? -1 : 1;
                x = direction < 0 ? 59 : ui.W-59;
                y = ui.H*.43f;
                float end = x+direction*(29+3*Mathf.Sin(worldTime*4.7f));
                ui.Line(end-direction*9,y-21,end,y-12,tint,3);
                ui.Line(end-direction*9,y-3,end,y-12,tint,3);
            }
            else y = Mathf.Clamp(y-41,170,ui.H-200);
            ui.IconAt(Icon.Waypoint,x,y-12,33,tint);
            int extra = icon == Icon.None ? 0 : 24;
            ui.Fill(x-27-extra/2,y+8,54+extra,25,ShadeColor,10);
            if (extra > 0) ui.IconAt(icon,x-22,y+20,22);
            ui.Mid(x-26+extra/2,y+8,52,25,$"{Mathf.CeilToInt(dist)} m",14,Pale,true);
        }
    }
}

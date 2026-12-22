using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void Ingredients(float x, float y, float w, IReadOnlyList<Cost> costs, int coins = 0, int copies = 1)
        {
            int count = 0;
            foreach (var cost in costs)
            {
                int have = game.Bag(cost.Item);
                float row = y + count++*39;
                ui.IconAt((Icon)cost.Item,x+16,row+16,29);
                ui.Left(x+41,row,w-149,32,NameOf(cost.Item),16,Pearl);
                int required = cost.Count*copies;
                ui.Right(x+w-106,row,106,32,$"{have}  /  {required}",17,have < required ? Sunset : Sea,true);
            }
            if (coins == 0) return;
            coins *= copies;
            ui.IconAt(Icon.Coin,x+16,y+count*39+16,29);
            ui.Left(x+41,y+count*39,w-149,32,T("金币","Coins"),16,Pearl);
            ui.Right(x+w-142,y+count*39,142,32,$"{game.Coins}  /  {coins}",17,game.Coins < coins ? Sunset : Sea,true);
        }

        private static Icon CraftIcon(Recipe id) =>
            id == Recipe.Tonic ? Icon.Tonic : GearIcon(Rules.Plan(id).Slot,Rules.Plan(id).Tier);

        private void Forge()
        {
            Dim();
            const float w = 940, h = 678;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("岛上工作台","Workbench"),T("装备按顺序制作，旧装备会保留。","Forge in order. Earlier tiers remain available."),Icon.Bench);
            Money(x+w-105,y+46);
            if (recipe != Recipe.Tonic) FittingButton(x+w-387,y+26);
            for (int i = 0; i < Rules.Recipes.Count; i++)
            {
                var id = (Recipe)i;
                float row = y+113+i*76, col = x+31;
                bool hot = ui.Area(col,row,359,69,new ActionKey(ActionId.Recipe,i));
                bool on = recipe == id;
                var allowed = game.CanCraft(id);
                ui.Fill(col,row,359,69,hot ? Hover : on ? Active : Glass,7);
                if (on) ui.Border(col,row,359,69,Edge,1,7);
                ui.IconAt(CraftIcon(id),col+35,row+34,43,Fade(Color.white,allowed == Result.Locked ? .54f : 1));
                ui.Left(col+72,row,198,69,NameOf(id),18,on ? Pale : Ivory,true);
                switch (allowed)
                {
                    case Result.AlreadyOwned: ui.IconAt(Icon.Check,col+321,row+34,22,Sea); break;
                    case Result.Locked: ui.IconAt(Icon.Lock,col+321,row+34,21,Muted); break;
                    default:
                        if (allowed == Result.Ok) ui.IconAt(Icon.Star,col+321,row+34,22,Honey);
                        break;
                }
            }

            float ax = x+411, ay = y+113;
            ui.Fill(ax,ay,497,525,Glass,9);
            ui.IconAt(CraftIcon(recipe),ax+67,ay+72,77);
            ui.Left(ax+130,ay+30,335,45,NameOf(recipe),24,Pale,true);
            Blueprint plan = Rules.Plan(recipe);
            var next = game.Project(game.Worn.With(plan.Slot,plan.Tier));
            string stats = recipe == Recipe.Tonic ? T($"一次恢复 {Rules.TonicHeal} 生命",$"Restores {Rules.TonicHeal} HP") :
                plan.Slot == Gear.Blade ? T("攻击 ","ATK ") + $"{game.Attack} → {next.Attack}    " +
                    T("暴击 ","Crit ") + $"{game.CritPercent}% → {next.CritPercent}%" :
                T("减伤 ","Armor ") + $"{game.Defense}% → {next.Defense}%    " +
                    T("生命 ","HP ") + $"{game.MaxHealth} → {next.MaxHealth}";
            ui.Left(ax+131,ay+78,335,32,stats,17,Sea,true);
            ui.Fill(ax+31,ay+132,433,1,Divider);
            ui.Left(ax+32,ay+152,259,29,T("制作材料","Materials"),17,Ivory,true);
            ui.Right(ax+282,ay+152,180,29,T("持有 / 所需","Held / needed"),15,Muted);
            var target = ForgeTarget;
            Ingredients(ax+33,ay+199,430,plan.Cost,plan.Coins,target.Quantity);
            if (recipe == Recipe.Tonic) Brewing(ax+33,ay+261);
            Result state = game.CanCraft(recipe,target.Quantity);
            string hint = state switch
            {
                Result.Locked when !game.Discovered(plan.Discovery) =>
                    T("收集解锁   ","Gather to unlock   ") + Progress(plan.Discovery.Item,plan.Discovery.Count),
                Result.Locked => T("请先制作  ","Craft first    ")+NameOf(plan.Slot,plan.Tier-1),
                Result.Ok => recipe == Recipe.Tonic ? T($"酿造后背包中有 {game.Bag(Item.Tonic)+bottles} 瓶",
                    $"{game.Bag(Item.Tonic)+bottles} tonics in your bag after brewing") :
                    T("制作后自动装备","Automatically equipped"),
                _ => Reason(state)
            };
            ui.Mid(ax+25,ay+369,447,52,hint,17,state == Result.Ok ? Pearl : Pale);
            ui.Button(ax+33,ay+436,155,57,TrackLabel(target),ActionId.Pin,false,Icon.None,target.Eligible(game));
            ui.Button(ax+201,ay+436,263,57,recipe == Recipe.Tonic ? T($"酿造   × {bottles}",$"Brew   × {bottles}") :
                T("制作并装备","Craft and equip"),ActionId.Craft,true,Icon.None,state == Result.Ok);
            CloseButton(x+w-69,y+26);
        }

        private void Brewing(float x, float y)
        {
            int max = game.BrewLimit();
            ui.Left(x,y,210,33,T("酿造数量","Bottles")+"   × "+bottles,17,Ivory,true);
            ui.Right(x+214,y,213,33,T($"背包已有 {game.Bag(Item.Tonic)} 瓶",$"{game.Bag(Item.Tonic)} in your bag"),16,Muted);
            for (int i = 0; i < 5; i++)
            {
                int n = i switch { 0 => 1, 1 => 3, 2 => 5, 3 => 10, _ => 0 };
                bool chosen = n == bottles || n == 0 && bottles == max && max is not (1 or 3 or 5 or 10);
                string label = n == 0 ? T("最多 ","Max ")+max : "× "+n;
                ui.Button(x+77*i,y+43,n == 0 ? 121 : 71,44,label,new ActionKey(ActionId.Batch,n),
                    chosen,enabled:n != 0 || max > 0);
            }
        }

        private void HelperMenu()
        {
            var s = game.Lookup(station.Id).Value;
            Dim();
            const float w = 811, h = 534;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,NameOf(s.Kind)+"   Lv. "+s.Rank,T("离线时继续生产，库存满时暂停。","Works while away and pauses when full."),PartIcon(s.Kind));
            Money(x+w-107,y+46);
            float col = x+34, row = y+114;
            int cap = Rules.Capacity(s.Rank);
            int interval = Rules.Interval(s.Rank);
            float elapsed = Mathf.Clamp(Now-s.Since,0,interval);
            bool full = s.Stored == cap;
            ui.Fill(col,row,332,384,Glass,8);
            ui.IconAt((Icon)Rules.Product(s.Kind),col+166,row+72,91);
            ui.Mid(col,row+134,332,40,NameOf(Rules.Product(s.Kind)) + $"   {s.Stored} / {cap}",21,Pale,true);
            ui.Bar(col+31,row+192,270,12,full ? 1 : elapsed/interval,Sea);
            ui.Mid(col,row+212,332,37,full ? T("已满，请领取","Full. Collect to resume.") :
                T($"下一份还需 {Mathf.CeilToInt(interval-elapsed)} 秒",$"Next unit in {Mathf.CeilToInt(interval-elapsed)} s"),17,Pearl);
            ui.Mid(col,row+255,332,35,T($"每 {interval} 秒产出 1 份",$"1 item every {interval} s"),16,Muted);
            ui.Button(col+31,row+306,270,52,T("领取产物","Collect"),ActionId.Collect,true,Icon.None,s.Stored > 0);
            float right = x+399;
            bool max = s.Rank == Rules.MaxHelperLevel;
            ui.Left(right,row,379,46,max ? T("已达最高等级","Fully upgraded") :
                T($"升级至 {s.Rank+1} 级",$"Upgrade to Lv. {s.Rank+1}"),21,Pale,true);
            if (max)
            {
                ui.IconAt(Icon.Crest,right+176,row+167,143,Honey);
                ui.Mid(right,row+290,355,50,T("工坊里最得力的伙伴","A fine workshop companion"),18,Sea);
            }
            else
            {
                int next = s.Rank+1;
                ui.Left(right,row+52,366,31,T($"间隔 {Rules.Interval(next)} 秒    ·    容量 {Rules.Capacity(next)}",
                    $"{Rules.Interval(next)} s per unit    /    Capacity {Rules.Capacity(next)}"),17,Sea);
                ui.Fill(right,row+103,373,1,Divider);
                Ingredients(right,row+129,373,Rules.Upgrade(s.Rank),Rules.UpgradeFee(s.Rank));
                ui.Button(right,row+306,157,52,TrackLabel(new PlanTarget(s.Id)),ActionId.Pin);
                ui.Button(right+170,row+306,203,52,T("升级助手","Upgrade"),ActionId.Upgrade,true);
            }
            CloseButton(x+w-69,y+26);
        }

        private void Trading()
        {
            bool storage = page == Page.Storage;
            if (storage && packing != null) { PackingMenu(); return; }
            Dim();
            const float w = 955, h = 638;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,storage ? T("家园仓库","Island storage") : T("罗茜的杂货铺","Rosie’s provisions"),
                storage ? T("岛上的储物箱相互连通。","All chests on this island share these items.") :
                    T("“带上几颗红莓吧，去林地的路还很长。”","“Pack a few berries before you head into the Wilds.”"),
                storage ? Icon.Chest : Icon.Coin);
            Money(x+w-106,y+46);
            float col = x+31;
            ui.Left(col+17,y+105,126,34,T("物品","Item"),16,Muted);
            ui.Right(col+217,y+105,82,34,T("背包","Bag"),16,Muted);
            ui.Right(col+328,y+105,111,34,storage ? T("库存","Stored") : T("卖出单价","Sell price"),16,Muted);
            foreach (Item item in Rules.Items)
            {
                float row = y+149+(int)item*57;
                bool hot = ui.Area(col,row,457,51,new ActionKey(ActionId.Item,(int)item));
                ui.Fill(col,row,457,51,hot ? Hover : picked == item ? Active : Glass,6);
                if (item == picked) ui.Border(col,row,457,51,Edge,1,6);
                ui.IconAt((Icon)item,col+30,row+25,37);
                ui.Left(col+63,row,165,51,NameOf(item),17,picked == item ? Pale : Ivory,true);
                ui.Right(col+217,row,82,51,game.Bag(item).ToString(),17,Pearl);
                ui.Right(col+327,row,110,51,(storage ? game.InChest(item) : Rules.Value(item,false)).ToString(),
                    18,storage ? Sea : Honey,true);
            }
            col = x+512;
            float ay = y+122;
            ui.Fill(col,ay,410,477,Glass,9);
            ui.IconAt((Icon)picked,col+60,ay+67,76);
            ui.Left(col+122,ay+22,260,45,NameOf(picked),22,Ivory,true);
            int value = Rules.Value(picked,true);
            ui.Left(col+122,ay+70,265,35,storage ? T($"每种最多 {Rules.Stack}",$"Limit per item   {Rules.Stack}") :
                value > 0 ? T("买入单价  ","Buy price   ")+value : T("仅收购","Sell only"),16,Sea);
            ui.Fill(col+22,ay+129,365,1,Divider);
            ui.Left(col+26,ay+151,330,31,T("数量","Quantity"),16,Muted);
            int count = storage ? 4 : 3;
            for (int j = 0; j < count; j++)
            {
                int amount = j switch { 0 => 1, 1 => 5, 2 => 10, _ => 0 };
                float box = 362f/count;
                ui.Button(col+24+j*box,ay+193,box-6,46,amount == 0 ? T("全部","All") : "× "+amount,
                    new ActionKey(ActionId.Quantity,amount),amount == quantity);
            }
            if (storage) ui.Button(col+28,ay+256,354,44,T("整理多种材料","Organize materials"),
                ChestButton(tracking.HasValue ? ChestMode.Withdraw : ChestMode.Deposit),false,Icon.Chest);
            else ui.Mid(col+20,ay+255,370,49,
                picked == Item.Heart ? T("破晓装备、星核台与灯塔用料，无法回购。","Dawn gear, relay or beacon. No buyback.") :
                    T("购买的材料不增加累计收集。","Purchased items do not unlock recipes."),
                15,picked == Item.Heart ? Sunset : Muted);
            ui.Button(col+28,ay+318,354,54,storage ? T("存入仓库","Deposit") :
                value == 0 ? T("无法购买","Unavailable") : T("买入    −","Buy    −")+quantity*value,
                storage ? new ActionKey(ActionId.Transfer,1) : ActionId.Buy,
                false,Icon.None,storage || value > 0);
            ui.Button(col+28,ay+390,354,54,storage ? T("取回背包","Withdraw") :
                (ConfirmingSale ? T("确认出售    +","Confirm sale    +") : T("卖出    +","Sell    +")) +
                quantity*Rules.Value(picked,false),storage ? new ActionKey(ActionId.Transfer,0) : ActionId.Sell,
                true,danger: ConfirmingSale);
            CloseButton(x+w-69,y+26);
        }
    }
}

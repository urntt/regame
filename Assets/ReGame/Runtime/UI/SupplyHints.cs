using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private PlanTarget? pinnedProject;
        // Inventory can change through a different path than the UI that pinned the project.
        // Never feed a completed target's empty step into labels or navigation.
        private PlanTarget? tracking
        {
            get => game != null && pinnedProject is PlanTarget target && target.Eligible(game)
                ? pinnedProject : null;
            set => pinnedProject = value;
        }
        private string CabinHint => T($"{Hot(Bind.Build)}   建造    ·    {Hot(Bind.Assist)}   小屋图纸",$"{Hot(Bind.Build)}   Build    ·    {Hot(Bind.Assist)}   Cabin plan");
        private SupplyPlan? ActivePlan => (tracking ?? PlanTarget.Suggest(game))?.Next(game);

        private bool Following(PlanTarget target) => tracking.HasValue && tracking.Value.Equals(target);

        private string Label(PlanTarget target)
        {
            if (target.Order is BeaconOrder order) return OrderName(order);
            if (target.House.HasValue) return T("小屋图纸","Cabin plan");
            if (target.Part.HasValue) return NameOf(target.Part.Value);
            if (target.Craft.HasValue) return NameOf(target.Craft.Value)+(target.Quantity > 1 ? " ×"+target.Quantity : "");
            var helper = game.Lookup(target.HelperId).Value;
            return NameOf(helper.Kind) + "   Lv. " + (helper.Rank+1);
        }

        private void ToggleTracking()
        {
            if (waypoint != null && page == Page.Play && !building)
            {
                SetMark(null);
                return;
            }
            if (guidingSong && page == Page.Play && !building)
            {
                guidingSong = false;
                Notify(T("已取消追踪","Tracking cleared"),Pearl,1.2f);
                return;
            }
            PlanTarget? target = page switch
            {
                Page.Play when building && blueprint != null => new PlanTarget(blueprint.Plan),
                Page.Play when building => new PlanTarget(part),
                Page.Craft => ForgeTarget,
                Page.Fitting => MissingGear(),
                Page.Workshop => new PlanTarget(station.Id),
                Page.Beacon when activeOrder is BeaconOrder quote => new PlanTarget(quote),
                _ => null
            };
            if (target.HasValue && !Following(target.Value))
            {
                if (!target.Value.Eligible(game)) return;
                waypoint = null;
                guidingSong = false;
                tracking = target;
                Notify(T("已追踪  ","Tracking   ")+Label(tracking.Value),Sea,1.6f);
            }
            else
            {
                if (!tracking.HasValue) return;
                tracking = null;
                Notify(T("已取消追踪","Tracking cleared"),Pearl,1.2f);
            }
            sounds.Sound(Cue.Turn,.65f);
        }

        private void Completed(PlanTarget target)
        {
            if (Following(target) || !tracking.HasValue) tracking = null;
        }

        private string TrackLabel(PlanTarget target) => Following(target) ?
            T($"{Hot(Bind.Track)}   取消追踪",$"{Hot(Bind.Track)}   Unpin") : T($"{Hot(Bind.Track)}   追踪材料",$"{Hot(Bind.Track)}   Track");

        private Region SupplyRegion(SupplyPlan plan)
        {
            if (plan.Need == SupplyNeed.Coins) return Region.Harbor;
            if (plan.Need is not (SupplyNeed.Material or SupplyNeed.Discovery)) return Region.Home;
            return plan.Required.Item switch
            {
                Item.Iron or Item.Crystal or Item.Amber => Region.Wilds,
                Item.Heart => game.VaultOpen ? Region.Vault : Region.Wilds,
                _ => level.Zone == Region.Wilds && level.Nearest(plan.Required.Item,hero.Position) != null ?
                    Region.Wilds : Region.Home
            };
        }

        private string NeedText(SupplyPlan plan)
        {
            var required = plan.Required;
            string material = NameOf(required.Item);
            string need = material + " ×" + (required.Count-game.Bag(required.Item));
            string prefix = tracking.HasValue && !Following(plan.Step) && plan.Need != SupplyNeed.None ?
                Label(plan.Step)+"   ·   " : "";
            return prefix + (plan.Need switch
            {
                SupplyNeed.Discovery => T("收集解锁   ","Unlock   ")+Progress(required.Item,required.Count),
                SupplyNeed.Storage => T("仓库可取   ","In storage   ")+material+" ×"+game.InChest(required.Item),
                SupplyNeed.Output => T("助手已产出   ","Helper ready   ")+material,
                SupplyNeed.Coins => T($"还差 {plan.Fee-game.Coins} 金币",$"Earn {plan.Fee-game.Coins} more coins"),
                SupplyNeed.Material => T("还需   ","Still need   ")+need,
                _ => T("材料齐备   ·   ","Ready   ·   ")+Label(plan.Step)
            });
        }

        private string PlanningHint(SupplyPlan plan)
        {
            Region where = SupplyRegion(plan);
            if (where != level.Zone) return ToIsland(where);
            switch (plan.Need)
            {
                case SupplyNeed.Coins: return T("找罗茜卖出多余材料","Sell spare materials to Rosie");
                case SupplyNeed.Output: return T($"靠近助手按 {Hot(Bind.Use)} 领取",$"{Hot(Bind.Use)}   Collect from the helper");
                case SupplyNeed.Storage: return T($"靠近储物箱按 {Hot(Bind.Use)} 取出",$"{Hot(Bind.Use)}   Withdraw from a storage chest");
                case SupplyNeed.None:
                    if (plan.Step.Order.HasValue) return T($"{Hot(Bind.Use)}   在西北灯塔打开航运簿",$"{Hot(Bind.Use)}   At the NW lighthouse logbook");
                    if (plan.Step.House.HasValue) return T($"{Hot(Bind.Build)}   继续按图纸建造",$"{Hot(Bind.Build)}   Continue the cabin plan");
                    if (plan.Step.Part.HasValue)
                    {
                        if (!tracking.HasValue && game.CurrentGoal == Goal.Roof) return CabinHint;
                        var piece = plan.Step.Part.Value;
                        return T($"{Hot(Bind.Build)}   建造",$"{Hot(Bind.Build)}   Build")+"    ·    "+ PartSlot(piece)+"   "+NameOf(piece);
                    }
                    return plan.Step.Craft.HasValue ? T($"{Hot(Bind.Use)}   在工作台制作",$"{Hot(Bind.Use)}   Craft at the workbench") :
                        T($"{Hot(Bind.Use)}   升级这台助手",$"{Hot(Bind.Use)}   Upgrade this helper");
            }
            return plan.Required.Item switch
            {
                Item.Iron => T("瞄准橙色矿脉，按住左键","Hold LMB on an orange vein"),
                Item.Crystal => T("瞄准紫色晶簇，按住左键","Hold LMB on violet crystals"),
                Item.Amber => T("击败林地生物可获得灵珀","Defeat creatures in the Wilds"),
                Item.Heart when !game.VaultOpen => T("先打败北方的遗迹守卫","Defeat Stonewatch to open the vault"),
                Item.Heart => T("击败星冕守望者","Defeat the Astral Warden"),
                Item.Berry => T("对准低矮的红莓丛，按住左键","Hold LMB on a sunberry bush"),
                Item.Stone => T("对准灰色岩石，按住左键","Hold LMB on a grey rock"),
                _ => T("对准树干，按住左键","Hold LMB on a tree trunk")
            };
        }

        private string ToIsland(Region where) => T($"{Hot(Bind.Map)}   航图    ·    前往",$"{Hot(Bind.Map)}   Map    ·    Visit ")+NameOf(where);

        private Vector3? SupplyPoint(SupplyPlan plan)
        {
            if (level.Zone != SupplyRegion(plan)) return level.Gate+Y(2.5f);
            if (plan.Need == SupplyNeed.Storage) return level.Find(Piece.Chest)?.Position;
            if (plan.Need is SupplyNeed.Discovery or SupplyNeed.Material)
            {
                if (plan.Required.Item == Item.Amber) return encounter.Nearest(hero.Position,Beast.Moss)?.Center ??
                    encounter.Nearest(hero.Position,Beast.Wisp)?.Center;
                if (plan.Required.Item == Item.Heart) return encounter.Boss?.Center;
                return level.Nearest(plan.Required.Item,hero.Position)?.Target;
            }
            if (plan.Need == SupplyNeed.None && plan.Step.Order.HasValue) return BeaconMarker();
            if (plan.Need == SupplyNeed.None && plan.Step.Craft.HasValue) return level.Find(Piece.Bench)?.Position;
            if (plan.Need == SupplyNeed.None && plan.Step.House is CabinPlan house)
                return Building.Foundation(house.X,house.Z)+Y(1.12f);
            int id = plan.Need == SupplyNeed.Output ? plan.SourceId : plan.Step.HelperId;
            if (id > 0)
                foreach (var building in level.Houses)
                    if (building.Id == id) return building.Position;
            return null;
        }
    }
}

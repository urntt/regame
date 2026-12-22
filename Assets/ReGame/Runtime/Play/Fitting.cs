using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private FittingStage fitting;
        private Page fittingOrigin;
        private bool turningModel, hideFitting;
        private Gear selectedPart;

        private void OpenFitting()
        {
            if (page is not (Page.Journal or Page.Craft) || fitting != null) return;
            var kit = game.Worn;
            selectedPart = Gear.Blade;
            if (page == Page.Craft && recipe != Recipe.Tonic)
            {
                var design = Rules.Plan(recipe);
                selectedPart = design.Slot;
                kit = kit.With(selectedPart,design.Tier);
            }
            turningModel = hideFitting = false;
            fittingOrigin = page;
            fitting = new FittingStage(transform,paint,kit,game.Sail);
            sky.StudioLight();
            Go(Page.Fitting);
        }

        private void ReleaseFitting()
        {
            fitting.Release();
            fitting = null;
            sky.Set(level.Zone,level.Eclipse);
            if (level.Zone == Region.Home) sky.Daylight(SkyTime);
        }

        private PlanTarget? MissingGear()
        {
            var kit = fitting.Kit;
            Gear preferred = selectedPart;
            for (int n = 0; n < 2; n++)
            {
                int wanted = preferred == Gear.Blade ? kit.Blade : kit.Coat;
                if (wanted > game.Owned(preferred))
                {
                    foreach (var id in Rules.Recipes)
                    {
                        var design = Rules.Plan(id);
                        if (design.Slot == preferred && design.Tier == wanted) return new PlanTarget(id);
                    }
                }
                preferred = preferred == Gear.Blade ? Gear.Coat : Gear.Blade;
            }
            return null;
        }

        private void ChangeSet(ActionKey action)
        {
            if (page != Page.Fitting) return;
            var kit = fitting.Kit;
            switch (action.Id)
            {
                case ActionId.TryBlade:
                case ActionId.TryCoat:
                    selectedPart = action.Id == ActionId.TryBlade ? Gear.Blade : Gear.Coat;
                    kit = kit.With(selectedPart,action.Value);
                    break;
                case ActionId.TryRelic: kit = kit.With((Relic)action.Value); break;
                case ActionId.ResetSet:
                    kit = game.Worn;
                    fitting.Adjust(0,0,true);
                    break;
                case ActionId.ApplySet:
                    var result = game.Equip(kit);
                    if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
                    OutfitChanged();
                    sounds.Sound(Cue.Forge,.72f);
                    Notify(T("已换上这套装备","Outfit equipped"),Sea,1.5f);
                    return;
            }
            if (!kit.Valid) return;
            alertTime = 0;
            fitting.Try(kit);
            fitting.Pose(eyes,worldTime,hero.Motion);
        }

        private void FittingInput(PlayerInput input, float dt)
        {
            if (takingPhoto) return;
            if (input.Hide || hideFitting && (input.Cancel || input.Skill))
            {
                turningModel = false;
                hideFitting = !hideFitting;
                ui.ResetInput();
                return;
            }
            if (input.Cancel || input.Skill || input.Bag) { Back(); return; }
            if (input.Photo) { TakePhoto(); return; }
            if (input.Rotate) { ChangeSet(ActionId.ResetSet); return; }
            if (input.Track && MissingGear().HasValue) { ToggleTracking(); return; }
            var action = ui.Read(input);
            if (input.Attack)
                turningModel = action.Id == ActionId.None && (hideFitting || Mathf.Abs(ui.Pointer.x-ui.X) < 279);
            if (!input.Held) turningModel = false;
            float rotate = input.Move.x*dt*107;
            if (turningModel) rotate -= Mathf.Clamp(input.Look.x*.39f/ui.Scale,-60,60);
            fitting.Adjust(rotate,input.Scroll*.137f+input.Move.y*dt*.96f,false);
            fitting.Pose(eyes,worldTime,hero.Motion);
            if (!hideFitting) Dispatch(action);
        }
    }
}

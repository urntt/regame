using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private bool building;
        private Piece part;
        private Finish finish;
        private const int BasicParts = (int)Piece.Bed;
        private bool Furnishing => part >= Piece.Bed;
        private int FirstPart => Furnishing ? BasicParts : 0;
        private int PageParts => Furnishing ? Rules.Pieces.Count-BasicParts : BasicParts;
        private static int PartSlot(Piece kind) => 1+(int)kind%BasicParts;
        private int orientation;
        private Structure plan;
        private Result placement;
        private Building preview, targeted, fixture, station;
        private float salvageProgress;
        private bool salvaged;
        private const float BuildReach = 8.6f;
        private const float DismantleTime = .54f;
        private static Icon PartIcon(Piece type) => (Icon)((int)Icon.Floor+(int)type);

        private void BuildMode(bool active)
        {
            if (active && level.Zone != Region.Home)
            {
                Notify(Reason(Result.NeedHome),Sunset);
                return;
            }
            building = active;
            EndBlueprint();
            sounds.Sound(Cue.Toggle,.64f);
            if (preview != null) preview.Erase();
            preview = targeted = fixture = null;
            site = null;
            chime = null;
            atGate = salvaged = false;
            salvageProgress = 0;
            if (active)
            {
                part = ActivePlan?.Step.Part ?? Piece.Floor;
                orientation = (Mathf.RoundToInt(hero.Yaw/90)+2) & 3;
                if (tracking?.House is CabinPlan pinned) BeginBlueprint(pinned);
            }
            else
            {
                fx.SubmitHints();
                resumeInput.Arm(false);
            }
            hero.Pose(0,building);
        }

        private Structure AimPart(bool footprint = false)
        {
            Ray ray = hero.Ray;
            float distance = ray.direction.y < -.01f ? -ray.origin.y/ray.direction.y : float.PositiveInfinity;
            float offset = Vector3.Dot(hero.Position-ray.origin,hero.Facing);
            Vector3 p = ray.GetPoint(Mathf.Clamp(distance,offset+.68f,offset+5.5f));
            int gx = Mathf.RoundToInt(p.x/Rules.Tile), gz = Mathf.RoundToInt(p.z/Rules.Tile);
            if (gx == 0) gx = p.x >= 0 ? 1 : -1;
            if (targeted != null && (footprint || part != Piece.Floor))
            {
                Structure hit = game.Lookup(targeted.Id).Value;
                if ((footprint || hit.Kind != Piece.Stairs) && game.HasFloor(hit.X,hit.Z)) { gx = hit.X; gz = hit.Z; }
            }
            if (!footprint && part != Piece.Floor && !Rules.Facility(part) && !game.HasFloor(gx,gz))
            {
                // A near miss still selects a visible supporting tile, including in over-the-shoulder view.
                float best = 2.4f * 2.4f;
                foreach (var piece in game.Buildings)
                {
                    if (piece.Kind != Piece.Floor) continue;
                    Vector3 floor = Building.Foundation(piece.X,piece.Z);
                    float d = (floor-p.Flat()).sqrMagnitude;
                    if (d >= best) continue;
                    gx = piece.X;
                    gz = piece.Z;
                    best = d;
                }
            }
            return new Structure(part,gx,gz,orientation,finish);
        }

        private Result CanPlace(Structure candidate)
        {
            var test = game.Preview(candidate);
            if (test != Result.Ok) return test;
            Vector3 position = Building.Location(game,candidate);
            Vector3 local = Turn(-candidate.Face*90)*(hero.Position-position);
            if (local.Flat().sqrMagnitude > BuildReach*BuildReach) return Result.OutOfRange;
            float px = Mathf.Abs(local.x), pz = Mathf.Abs(local.z);
            bool blocks = candidate.Kind switch
            {
                Piece.Floor => px < 1.87f && pz < 1.87f && local.y < Cabin.Deck,
                Piece.Wall or Piece.Door => px < 1.9f && Mathf.Abs(local.z-Cabin.Edge) < .51f && local.y < Cabin.WallTop,
                Piece.Railing => px < 1.9f && Mathf.Abs(local.z-Cabin.Edge) < .51f && local.y < 1.22f,
                Piece.Roof => local.y + 1.85f >= Cabin.WallTop && px < 1.94f && pz < 1.94f,
                Piece.Stairs => px < 1.44f && local.z >= 1.22f && local.z < 3.65f && local.y < Cabin.Deck-.04f,
                Piece.Bench => px < 1.45f && pz < .97f,
                Piece.Chest => px < 1.25f && pz < .88f,
                Piece.Lantern => px < .708f && pz < .708f,
                Piece.Bed => px < 1.559f && Mathf.Abs(local.z-Cabin.BedOffset) < .971f,
                Piece.Gardener => px < 1.196f && pz < 1.196f,
                _ => px < 1.13f && pz < 1.13f
            };
            return blocks ? Result.Blocked : Result.Ok;
        }

        private void BuildStep(PlayerInput cmd, float dt)
        {
            if (cmd.Skill) { BuildMode(false); return; }
            if (cmd.Blueprint)
            {
                if (blueprint != null)
                {
                    if (tracking?.House != null) tracking = null;
                    EndBlueprint();
                    part = Piece.Floor;
                }
                else BeginBlueprint();
                sounds.Sound(Cue.Turn,.72f);
            }
            if (blueprint != null && (cmd.Slot > 0 || cmd.Scroll != 0 || cmd.BuildPage))
            {
                EndBlueprint();
                part = Piece.Floor;
            }
            if (cmd.Palette)
            {
                finish = (Finish)(((int)finish+1)%Rules.Finishes.Count);
                sounds.Sound(Cue.Tap,.72f);
            }
            if (blueprint != null)
            {
                BlueprintStep(cmd);
                return;
            }
            if (cmd.BuildPage)
            {
                part = Furnishing ? Piece.Floor : Piece.Bed;
                sounds.Sound(Cue.Turn,.66f);
            }
            if (cmd.Slot > 0 && cmd.Slot <= PageParts) part = (Piece)(FirstPart+cmd.Slot-1);
            if (cmd.Scroll != 0) part = (Piece)(FirstPart+((int)part-FirstPart-cmd.Scroll+PageParts)%PageParts);
            if (cmd.Rotate) orientation = (orientation+1)%4;
            if (cmd.Track) ToggleTracking();
            Building previous = targeted;
            targeted = level.Intersect(hero.Ray,hero.Head,BuildReach);
            if (cmd.Action && !cmd.HeldSalvage && targeted != null) Repaint();
            if (previous != targeted || !cmd.HeldSalvage) salvageProgress = 0;
            if (!cmd.HeldSalvage) salvaged = false;
            if (cmd.HeldSalvage && !salvaged)
            {
                if (targeted == null)
                {
                    if (cmd.Salvage) Notify(T("准星对准需要回收的构件","Aim at a placed part"),Pale,1.4f);
                }
                else
                {
                    salvageProgress += dt;
                    if (salvageProgress >= DismantleTime)
                    {
                        salvaged = true;
                        Structure old = game.Lookup(targeted.Id).Value;
                        Result status = game.Remove(old.Id);
                        if (status == Result.Ok)
                        {
                            sounds.Sound(Cue.Salvage);
                            level.Remove(targeted);
                            Completed(new PlanTarget(old.Id));
                            level.ClearPlots(game);
                            fx.Scatter(Building.Foundation(old.X,old.Z)+Y(.65f),Pine,22);
                            Notice(PartIcon(old.Kind),T("回收  ","Refunded   ") + NameOf(old.Kind),Pale);
                            profiles.Flush(Now);
                            targeted = null;
                        }
                        else Notify(Reason(status),Sunset);
                        salvageProgress = 0;
                    }
                }
            }
            plan = AimPart();
            placement = CanPlace(plan);
            ShowPart(dt,!cmd.HeldSalvage && placement != Result.OffGrid);
            Grid();
            if (!cmd.Attack || cmd.HeldSalvage || cmd.Action) return;
            if (PlaceOne()) placement = CanPlace(plan);
        }

        private void ShowPart(float dt, bool visible)
        {
            level.PreviewPlot(visible && (placement == Result.Ok || placement == Result.NeedItems)
                ? blueprint?.Plan.Step(CabinPlan.StairIndex) ?? plan : null);
            if (preview == null || preview.Kind != part || preview.Style != finish)
            {
                preview?.Erase();
                preview = new Building(plan,level.Root,paint.Preview,true);
            }
            preview.Root.gameObject.SetActive(visible);
            preview.SetPose(Building.Location(game,plan),plan.Face);
            preview.Animate(worldTime,dt);
            paint.Preview.SetColor("_Tint",placement == Result.Ok ? C(0x50fff1,68) : C(0xff5c5a,67));
        }

        private bool PlaceOne()
        {
            Result check = CanPlace(plan);
            if (check != Result.Ok) { Notify(Reason(check),Sunset,1.2f); return false; }
            check = game.Place(plan,Now,out var placed);
            if (check != Result.Ok) { Notify(Reason(check),Sunset); return false; }
            level.Install(game,placed);
            Completed(new PlanTarget(placed.Kind));
            sounds.Sound(Cue.Place);
            level.ClearPlots(game);
            fx.Scatter(Building.Location(game,placed)+Y(.62f),Gold,28);
            fx.Pulse(Building.Location(game,placed)+Y(.13f),Aqua,2.1f);
            if (blueprint == null) Notice(PartIcon(placed.Kind),NameOf(placed.Kind)+T("  已建造","   Built"),Sea);
            RefreshStats();
            profiles.Flush(Now);
            return true;
        }

        private void Repaint()
        {
            if (targeted.Style == finish) return;
            Result result = game.Paint(targeted.Id,finish);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            var data = game.Lookup(targeted.Id).Value;
            level.Remove(targeted);
            targeted = level.Install(game,data);
            Physics.SyncTransforms();
            sounds.Sound(Cue.Place,.76f);
            fx.Scatter(targeted.Position,Cabin.For(finish).Tile,18);
            Notice(PartIcon(data.Kind),NameOf(data.Kind)+"   ·   "+NameOf(finish),Sea);
            profiles.Flush(Now);
        }

        private void Grid()
        {
            var m = fx.Hints;
            for (int x = -Rules.RadiusX; x <= Rules.RadiusX; x++)
            for (int z = -Rules.RadiusZ; z <= Rules.RadiusZ; z++)
            {
                if (!Construction.InBounds(x,z)) continue;
                Vector3 p = Building.Foundation(x,z);
                bool active = plan.At(x,z);
                if ((p-hero.Position).sqrMagnitude > 106 && !active) continue;
                p.y = (game.HasFloor(x,z) ? Cabin.Deck : 0)+.047f;
                Color32 tint = active ? placement == Result.Ok ? C(0x5cfff1,247) : C(0xff6b42,244) : C(0xfff7c9,96);
                float width = active ? .068f : .024f;
                m.Ring(p,Vector3.up,2.099f,width,tint,4,Mathf.PI*.25f);
                if (!active) continue;
                var v = Turn(plan.Face*90);
                Vector3 a = p+v*V(0,.01f,1.39f);
                m.Tri(a+v*V(-.29f,0,-.39f),a+v*V(.29f,0,-.39f),a,tint,Vector3.up);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 corner = p+Turn(i*90)*V(1.457f,0,1.457f);
                    m.Cone(corner,corner+Y(.42f),.064f,.018f,tint,4);
                }
            }
        }

        private void Use(Building house)
        {
            Structure? data = game.Lookup(house.Id);
            if (!data.HasValue) return;
            station = house;
            var info = data.Value;
            switch (info.Kind)
            {
                case Piece.Door:
                    if (info.Open && house.InDoor(hero))
                    {
                        Notify(T("请先离开门口","Step out of the doorway"),Sunset);
                        return;
                    }
                    if (game.Toggle(info.Id) == Result.Ok)
                    {
                        house.Open(!info.Open);
                        sounds.Sound(Cue.Door);
                        Physics.SyncTransforms();
                        profiles.Flush(Now);
                    }
                    break;
                case Piece.Bench:
                    recipe = Recipe.IronBlade;
                    foreach (var id in Rules.Recipes)
                        if (game.CanCraft(id) == Result.Ok) { recipe = id; break; }
                    recipe = ActivePlan?.Step.Craft ?? recipe;
                    bottles = tracking?.Craft == Recipe.Tonic ? tracking.Value.Quantity : 1;
                    Go(Page.Craft);
                    break;
                case Piece.Chest:
                    quantity = 1;
                    Go(Page.Storage);
                    if (tracking.HasValue && tracking.Value.Next(game).Need == SupplyNeed.Storage)
                        PreviewPacking(ChestMode.Withdraw);
                    break;
                case Piece.Bed: Go(Page.Rest); break;
                case Piece.Relay: Go(Page.Relay); break;
                default:
                    if (Rules.Helper(info.Kind)) Go(Page.Workshop);
                    break;
            }
        }
    }
}
